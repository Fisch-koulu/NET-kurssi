using System.Diagnostics;
using System.Numerics;
using Raylib_cs;

namespace Ruptus_kirjasto
{
    public class WrapAround
    {
        Vector2 position;
        Rectangle drawSource;
        Vector2 size;
        Texture2D texture;

        public Vector2 Position { get => position; set => position = value; }

        public WrapAround(Vector2 position, Texture2D t) 
        {
            drawSource = new Rectangle(0, 0, t.Width, t.Height);
            size = new Vector2(drawSource.Width/2, drawSource.Height/2);
        }

        /// <summary>
        /// Tarkistaa, meneekö objekti yli reunan.
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// Piirtää kuvan toiselle puolelle, kun menee yli reunan.
        /// </summary>
        /// <returns></returns>
        public bool OutOfBoundsDraw(Sprite sprite, float rotationRadians)
        {
            Vector2 newPos = position;
            //tarkista meneekö kuva yli näytön.
            //X-akseli
            if (position.X - size.X < 0)
            {
                //lisää X:n positioniin screenwidth, jotta se piirretään toiselle puolelle
                newPos.X += Raylib.GetScreenWidth();
                sprite.DrawRotated(newPos, rotationRadians);
                return true;
            }
            else if (position.X + size.X > Raylib.GetScreenWidth())
            {
                //miinusta X:n positionista screenwidth, jotta se piirretään toiselle puolelle
                newPos.X -= Raylib.GetScreenWidth();
                sprite.DrawRotated(newPos, rotationRadians);
                return true;
            }
            //Y-akseli
            if (position.Y - size.Y < 0)
            {
                //lisää Y:n positioniin screenheight, jotta se piirretään toiselle puolelle
                newPos.Y += Raylib.GetScreenHeight();
                sprite.DrawRotated(newPos, rotationRadians);
                return true;
            }
            else if (position.Y + size.Y > Raylib.GetScreenHeight())
            {
                //miinusta Y:n positionista screenheight, jotta se piirretään toiselle puolelle
                newPos.Y -= Raylib.GetScreenHeight();
                sprite.DrawRotated(newPos, rotationRadians);
                return true;
            }
            //jos ei mee, palauta false
            return false;
        }
    }
}
