using System.Numerics;
using Raylib_cs;
using Ruptus_kirjasto;

namespace Asteroids
{
    internal class Bullet
    {
        Vector2 position;
        Vector2 direction;
        float angleDeg;
        float bulletSpeed;

        //bullet timer juttu
        double interval = 10;

        //sprite
        Sprite sprite;
        Texture2D texture;

        //wrap
        WrapAround wrap;

        public Vector2 Position { get => position; set => position = value; }

        public Bullet(Vector2 position, Vector2 direction, Texture2D texture, float angleDeg, float bulletSpeed) 
        {
            this.position = position;
            this.direction = direction;
            this.angleDeg = angleDeg;
            this.bulletSpeed = bulletSpeed;
            this.texture = texture;

            this.texture.Height /= 2;
            this.texture.Width /= 2;

            //sprite
            sprite = new Sprite(this.texture);

            //wrap
            wrap = new WrapAround(position, texture);
        }

        public void BulletUpdate()
        {
            //tarkista kaikki wrap jutut ja laita wrapin position samaksi
            wrap.Position = position;
            wrap.OutOfBoundsDraw(sprite, angleDeg);
            //vaihda nykyinen position toiselle puollele jos tämä funktio on true
            if (wrap.OutOfBoundsCheck()) { position = wrap.Position; }

            //liikuta bullettia
            BulletMove();
        }

        public void BulletMove()
        {
            position += direction * bulletSpeed * Raylib.GetFrameTime();
        }

        public void BulletDraw()
        {
            sprite.DrawRotated(position, angleDeg);
            //Raylib.DrawCircleV(position, 2f, Color.White);
        }

        /// <summary>
        /// joku timer kunnes bullet katoaa
        /// </summary>
        /// <returns></returns>
        public bool BulletTime()
        {
            //interval--;
            if (interval < 0)
            {
                //lastShootTime = Raylib.GetTime();
                return true;
            }
            return false;
        }
    }
}
