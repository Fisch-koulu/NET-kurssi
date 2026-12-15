using Raylib_cs;
using System.Numerics;
using Ruptus_kirjasto;

namespace Asteroids
{
    internal class AsteroidRock
    {
        //mitä asteroid tarvitsee:
        Vector2 position;
        Vector2 direction;
        float radius;
        float speed;
        //kuinka monta kertaa pitää tuohota
        private int healthAmount = 2;

        //sprite
        Texture2D texture;
        private Sprite sprite;

        //wrap
        private WrapAround wrap;

        public Vector2 Position { get => position; set => position = value; }
        public float Radius { get => radius; set => radius = value; }
        public int HealthAmount { get => healthAmount; set => healthAmount = value; }

        public AsteroidRock(Vector2 position, Vector2 direction, float speed, Texture2D texture)
        {
            this.position = position;
            this.radius = texture.Height/2;
            this.direction = direction;
            this.speed = speed;
            this.texture = texture;

            //aseta sprite
            sprite = new Sprite(texture);

            wrap = new WrapAround(position, texture);
        }

        public void HalfAsteroid()
        {
            Random rand = new Random();

            //texture.Height /= 2;
            direction = new Vector2(
                rand.NextSingle() * 2f - 1f,
                rand.NextSingle() * 2f - 1f);
            direction = Vector2.Normalize(direction);
            speed += 10f;

            healthAmount--;
        }

        /// <summary>
        /// Updeittaa Asteroidin liikkumista ja out of bounds juttuja
        /// </summary>
        public void AsteroidUpdate()
        {
            //anna wrap positionille sama position
            wrap.Position = position;
            //piirrä se toiselle puollelle
            wrap.OutOfBoundsDraw(sprite, 0f);
            //katso onko asteroid out of bounds ja tee sen position wrap position,
            //että menee toiselle puolelle
            if (wrap.OutOfBoundsCheck()) { position = wrap.Position; }

            //viimeiseksi liikuta asteroidia
            TransformMove();
        }

        public void TransformMove()
        {
            position += direction * speed * Raylib.GetFrameTime();
        }

        public void Draw()
        {
            sprite.DrawRotated(position, 0f);
        }
        /*public void MirrorDraw(int x, int y)
        {
            Raylib.DrawCircleV(position + new Vector2(x,y), radius, Color.Red);
        }

        public bool OutOfBoundsCheck()
        {
            //tarkista meneekö objekti näytöstä yli/pois
            //X-akseli
            if (position.X < 0)
            {
                position.X += Raylib.GetRenderWidth();
                return true;
            }
            else if (position.X > Raylib.GetScreenWidth())
            {
                position.X -= Raylib.GetScreenWidth();
                return true;
            }
            //Y-akseli
            if (position.Y < 0)
            {
                position.Y += Raylib.GetRenderHeight();
                return true;
            }
            else if (position.Y > Raylib.GetScreenHeight())
            {
                position.Y -= Raylib.GetScreenHeight();
                return true;
            }
            //jos ei mee, palauta false
            return false;
        }

        public bool OutOfBoundsDraw()
        {
            //tarkista meneekö pallo näytöstä pois
            //X-akseli
            if (position.X - radius < 0) 
            {
                MirrorDraw(Raylib.GetScreenWidth(),0);
                return true; 
            }
            else if (position.X + radius > Raylib.GetScreenWidth()) 
            {
                MirrorDraw(-Raylib.GetScreenWidth(), 0);
                return true;
            }
            //Y-akseli
            if (position.Y - radius < 0) 
            {
                MirrorDraw(0, Raylib.GetScreenHeight());
                return true; 
            }
            else if (position.Y + radius > Raylib.GetScreenHeight()) 
            {
                MirrorDraw(0, -Raylib.GetScreenHeight());
                return true; 
            }
            //jos ei mee, palauta false
            return false;
        }*/
    }
}
