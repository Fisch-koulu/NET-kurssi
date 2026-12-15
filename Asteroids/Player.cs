using Raylib_cs;
using System.Numerics;
using Ruptus_kirjasto;

namespace Asteroids
{
    internal class Player
    {
        //pelaaja
        Texture2D texture;
        Rectangle drawSource;
        Rectangle rectDestination;
        Vector2 origin;

        Rectangle rect;
        Vector2 position;
        Vector2 size;

        //liikkuminen
        Vector2 velocity = Vector2.Zero;
        float acceleration = 100f;
        float maxSpeed;

        //suunta ja kääntyminen
        Vector2 direction;
        float turnSpeed;

        //radiaani: kaikki matemaattiset funktiot (Matrix, sin, cos) haluaa radiaanin.
        float angleRad = 0f;
        //astetita: helpompi laskea ihmiselle ja piirto funktio tarvitsee.
        float angleDeg;

        //ammukset
        public List<Bullet> bullets;
        KeyboardKey shootKey;
        double lastShootTime;
        double shootInterval = 1;
        float bulletShootSpeed = 100;
        Texture2D bulletTexture;

        //sprite
        Sprite sprite;
        public WrapAround wrap;

        //pisteet
        private int pisteet = 0;
        //private int elämät = 3;

        public int Pisteet { get => pisteet; set => pisteet = value; }
        public Vector2 Position { get => position; }

        //reset player
        Vector2 oldPos;
        Vector2 oldDir;

        //sound
        Sound laserSound;

        public Player(Texture2D texture, Texture2D bulletTexture, Vector2 position, float speed, float turnSpeed, KeyboardKey shootKey, Sound laserSound) 
        {
            //pelaajan paikka
            this.position = position;
            oldPos = position;
            //suunta
            direction = new Vector2(0,-1);
            oldDir = direction;
            size = new Vector2(texture.Width, texture.Height);
            rect = new Rectangle(position,size);

            //pelaajan liikkumis- ja kääntönopeus
            maxSpeed = speed;
            this.turnSpeed = turnSpeed;

            //muuttaa radiaanin asteiksi
            angleDeg = angleRad * Raylib.RAD2DEG;
            
            //ammusten luonti
            bullets = new List<Bullet>();
            this.shootKey = shootKey;
            //laser sound
            this.laserSound = laserSound;

            //sprite
            this.texture = texture;
            sprite = new Sprite(texture);

            wrap = new WrapAround(position, texture);

            //bulletin texture
            this.bulletTexture = bulletTexture;
        }

        public void Update()
        {
            /*if (Raylib.GetTime() - respawnTimer > respawWaitLength)
            {
                respawnTimer = Raylib.GetTime();
                Console.WriteLine(respawnTimer);
                return;
            }*/

            wrap.Position = position;
            wrap.OutOfBoundsDraw(sprite, angleRad);
            if (wrap.OutOfBoundsCheck()) { position = wrap.Position; }

            if (Raylib.IsKeyDown(KeyboardKey.W)) { Accelarate(); }
            Move();
            TurnMove();
            ShootUpdate();
        }

        private void Accelarate()
        {
            float deltaTime = Raylib.GetFrameTime();
            //velocity += acceleration * deltaTime;
            velocity += direction * acceleration * deltaTime;
            //Console.WriteLine($"{velocity} {acceleration} {deltaTime}");
            if (velocity.Length() > maxSpeed)
            {
                velocity = Vector2.Normalize(velocity) * maxSpeed;
            }
        }

        /// <summary>
        /// liikuu suoraan
        /// </summary>
        public void Move()
        {
            float deltaTime = Raylib.GetFrameTime(); //en enää jaksanut kirjoittaa uudeleen.
            
            //laske paikka
            position += velocity * deltaTime;
            //laske piirtopaikka
            rectDestination = new Rectangle(position, texture.Width/2f, texture.Height/2f);

            //rectangle saa saman paikan
            rect.X = position.X;
            rect.Y = position.Y;
        }

        /// <summary>
        /// Liikuttaa ja Kääntää pelaajaa. W liikutaan ja A/D käännytään.
        /// </summary>
        public void TurnMove()
        {
            //käännä pelaaja oikealle
            if (Raylib.IsKeyDown(KeyboardKey.D))
            {
                angleRad += turnSpeed * Raylib.GetFrameTime();
                angleDeg = angleRad * Raylib.RAD2DEG;
            }
            //käännä pelaaja vasemalle
            else if (Raylib.IsKeyDown(KeyboardKey.A))
            {
                angleRad -= turnSpeed * Raylib.GetFrameTime();
                angleDeg = angleRad * Raylib.RAD2DEG;
            }

            //tee/käytä Matrix
            Matrix3x2 rotationMatrix = Matrix3x2.CreateRotation(angleRad);
            //Y:-1 tarkoittaa ylöspäin
            direction = Vector2.Transform(-Vector2.UnitY, rotationMatrix);
        }

        /// <summary>
        /// Piirtää pelaajan, joka voi kääntyä.
        /// </summary>
        public void DrawPlayer()
        {
            sprite.DrawRotated(position, angleRad);
           // Raylib.DrawCircleV(position, texture.Height, Color.Green);
            /*trans = new Transforma(position, direction, 100f);
            trans.Move();
            position = trans.Position;
            rect.X = position.X;
            rect.Y = position.Y;
            Raylib.DrawRectanglePro(rect, rect.Size / 2f, angleDeg, Color.Red);*/
            //Raylib.DrawTexturePro(texture, drawSource, rectDestination, origin, angleDeg, Color.Red);
            //Raylib.DrawLineV(position + (direction * size / 2), position + (direction * size), Color.Blue);
        }

        /// <summary>
        /// Alus ampuu, kaikki siihen liittyvä.
        /// </summary>
        public void ShootUpdate()
        {
            if (Raylib.IsKeyPressed(shootKey) && Raylib.GetTime() - lastShootTime > shootInterval)
            {
                lastShootTime = Raylib.GetTime();

                Raylib.PlaySound(laserSound); //sound
                
                bullets.Add(new Bullet(position + (direction * (size * 2)), direction, bulletTexture, angleDeg, bulletShootSpeed));
            }
        }

        public void ResetShip()
        {
            position = oldPos;
            direction = oldDir;
            angleRad = 0f;
            velocity = new Vector2(0,0);
        }
    }
}
