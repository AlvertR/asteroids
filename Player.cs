using Raylib_cs;
using System.Numerics;

namespace Asteroids
{
    public class Player
    {
        public Player(float x, float y, float width, float height) 
        { 
            Bounds = new Rectangle(x, y, width, height);
            Points = 0;
            Lifes = 0;
        }

        public Rectangle Bounds { get; set; }
        //public float Speed { get; set; }
        public Direction Direction { get; set; }
        public int Points { get; set; }
        public int Lifes { get; set; }

        public void SetPositionX(float position)
        {
            Rectangle newRecX = new Rectangle(position, Bounds.Y, Bounds.Width, Bounds.Height);
            this.Bounds = newRecX;
        }

        public void SetPositionY(float position)
        {
            Rectangle newRecY = new Rectangle(Bounds.X, position, Bounds.Width, Bounds.Height);
            this.Bounds = newRecY;
        }

        public void Draw()
        {
            Raylib.DrawRectangleV(new Vector2(Bounds.X, Bounds.Y), new Vector2(Bounds.Width, Bounds.Height), Color.Red);
            Raylib.DrawTriangle(
                new Vector2(Bounds.X, Bounds.Y),
                new Vector2(160, 240),
                new Vector2(260, 240),
                Color.White
                );
        }
    }
}
