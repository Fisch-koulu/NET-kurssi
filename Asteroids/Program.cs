using Raylib_cs;
using System.Numerics;
using Ruptus_kirjasto;
using System.Diagnostics;

namespace Asteroids
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //niin paljon listoja...
            Program asteroids = new Program();
            asteroids.Run();
        }
        //Muuttujat:
        //asteroidit
        List<AsteroidRock> asteroidit = new List<AsteroidRock>();
        Texture2D asteroidTexture;

        //pelaaja
        Player player;
        Texture2D texture;
        int health = 3;

        //bullet
        Texture2D bulletTexture;

        //sound
        Sound laserSound;

        double invicibleTimer = Raylib.GetTime();
        double invicibleLength = 4;

        public void Run()
        {
            Raylib.InitWindow(600, 600, "Asteroids");
            Raylib.InitAudioDevice();
            
            //bullet
            bulletTexture = Raylib.LoadTexture("Images/laser_blue.png");

            //sound
            laserSound = Raylib.LoadSound("Sound/laser_sound.wav");

            //pelaaja
            texture = Raylib.LoadTexture("Images/ship_blue.png");
            player = new Player(texture, bulletTexture, Raylib.GetScreenCenter(), 300f, 4f, KeyboardKey.K, laserSound);

            //asteroidejen tekeminen
            asteroidTexture = Raylib.LoadTexture("Images/meteor_big.png");
            NewBoard();



            while (Raylib.WindowShouldClose() == false)
            {
                Update();
                Draw();
            }
            //vapauta kuva
            Raylib.UnloadTexture(texture);
            Raylib.UnloadTexture(asteroidTexture);
            Raylib.UnloadTexture(bulletTexture);
            //vapauta äänet
            Raylib.UnloadSound(laserSound);
            Raylib.CloseAudioDevice();
            //sulje ikkuna
            Raylib.WindowShouldClose();
        }

        public void Update()
        {
            //katso onko kaikki asteroidit tuhottu
            if (asteroidit.Count <= 0) 
            {
                NewBoard();
                player.ResetShip(); //ei voi tappa pelaaja heti
            }
            //liikuttaa asteroideja
            for (int i = 0; i < asteroidit.Count; i++)
            {
                asteroidit[i].AsteroidUpdate();
            }
            //liikuta pelaajaa
            player.Update();

            //ammus
            for (int i = player.bullets.Count - 1; i >= 0; --i)
            {
                player.bullets[i].BulletUpdate();
                //if (player.bullets[i].BulletTime()) { player.bullets.RemoveAt(i); }
            }

            //collisionit
            if (Raylib.GetTime() - invicibleTimer > invicibleLength)
            {
                CheckCollisionPlayer();
            }
            CheckCollisionBullet();
        }

        /// <summary>
        /// Tekee uuden asteroidin.
        /// </summary>
        public AsteroidRock CreateAsteroids(float size = 30f)
        {
            //random luku
            Random rand = new Random();
            //sunnan arpominen
            Vector2 randSuunta = new Vector2(
                rand.NextSingle() * 2f - 1f,
                rand.NextSingle() * 2f - 1f);
            randSuunta = Vector2.Normalize(randSuunta);
            //paikan arpominen
            Vector2 paikka = new Vector2();
            paikka.X = rand.Next(Raylib.GetScreenWidth());
            paikka.Y = rand.Next(Raylib.GetScreenHeight());


            //tee Asteroidi
            return new AsteroidRock(
                paikka,         //paikka
                randSuunta,     //suunta
                rand.Next(20, 40),  //nopeus
                asteroidTexture);   //asteroidin texture
        }

        public AsteroidRock SplitIntoNewAsteroid(AsteroidRock asteroid)
        {
            Random rand = new Random();
            Vector2 randSuunta = new Vector2(
                rand.NextSingle() * 2f - 1f,
                rand.NextSingle() * 2f - 1f);
            randSuunta = Vector2.Normalize(randSuunta);

            //laita vanhan asterodin paikka, size ja health
            Vector2 paikka = asteroid.Position;
            //float size = asteroid.Radius;
            AsteroidRock newAsteroid = new AsteroidRock(
                paikka,
                randSuunta,
                rand.Next(20, 40) + 20f,
                asteroidTexture);
            newAsteroid.HealthAmount = asteroid.HealthAmount;

            //palauta uusi asteroidi
            return newAsteroid;
        }

        /// <summary>
        /// Tarkista playerin ja asteroidin collision
        /// </summary>
        public void CheckCollisionPlayer()
        {
            //tarkistaa pelaajan ja asteroidin törmäys
            for (int a = asteroidit.Count - 1; a >= 0; --a)
            {
                if (Raylib.CheckCollisionCircles(
                    asteroidit[a].Position, asteroidit[a].Radius,
                    player.Position, texture.Height))
                {
                    Console.WriteLine("Hit player");
                    if (health <= 0)
                    {
                        GameOver();
                    } else
                    {
                        health--;
                        Reset();
                    }
                }
            }
        }

        /// <summary>
        /// Tatkistaa bulletin ja asteroidin collision.
        /// </summary>
        public void CheckCollisionBullet()
        {
            //tarkista viimeisin ammus
            for (int b = player.bullets.Count - 1; b >= 0; b--)
            {
                //katso kaikki asteroidit läpi
                for (int a = asteroidit.Count - 1; a >= 0; a--)
                {
                    Bullet checkBullet = player.bullets[b];
                    AsteroidRock checkAsteroid = asteroidit[a];

                    if (Raylib.CheckCollisionCircles(checkBullet.Position, 2f, checkAsteroid.Position, checkAsteroid.Radius))
                    {
                        //poista ammus
                        player.bullets.RemoveAt(b);

                        //katso onko pelaaja tuhonnut sen tarpeeksi
                        if (asteroidit[a].HealthAmount <= 0)
                        {
                            asteroidit.RemoveAt(a);
                            player.Pisteet++;
                        } 
                        //jos ei, luo 2 uutta asteroidia
                        else
                        {
                            asteroidit[a].HalfAsteroid();
                            asteroidit.Add(SplitIntoNewAsteroid(asteroidit[a]));
                        }

                        //skippaa loput asteroidit
                        break;
                    }
                }
            }
        }

        private void NewBoard()
        {
            //tee asteroidit
            for (int i = 0; i < 3; i++)
            {
                asteroidit.Add(CreateAsteroids());
            }
        }

        private void Reset()
        {
            player.ResetShip();
            invicibleTimer = Raylib.GetTime();
        }

        private void GameOver()
        {
            //resetoi player
            health = 3;
            Reset();
            //poista Asteroidit
            asteroidit.Clear();
            //tee uusi asteroid board
            NewBoard();
        }

        /// <summary>
        /// Pirtää pelin.
        /// </summary>
        public void Draw()
        {
            //aloita piirtäminen.
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            //piirrä peli
            for (int i = 0; i < asteroidit.Count; i++)
            {
                asteroidit[i].Draw();
                //Raylib.DrawCircleV(asteroidit[i].Position, asteroidit[i].Radius, Color.Magenta);
            }
            for (int i = 0; i < player.bullets.Count; ++i)
            {
                player.bullets[i].BulletDraw();
            }
            player.DrawPlayer();

            //lopeta piirtäminen.
            Raylib.EndDrawing();
        }
    }
}
