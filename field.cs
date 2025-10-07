//field.cs
using Raylib_cs;

namespace Field
{
    class Player
    {
        public float x;
        public float y;
        public Rectangle rect;

        public Player(float x, float y)

        {
            this.x = x;
            this.y = y;
            rect = new Rectangle(x, y, 50, 50);
        }

    }
}