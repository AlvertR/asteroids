using Raylib_cs;
using System.Numerics;

namespace Asteroids
{
    public class Player
    {
        public Player(float x, float y, float width, float height, float rSpeed) 
        { 
            Bounds = new Rectangle(x, y, width, height);
            Points = 0;
            Lifes = 0;
            RotationSpeed = rSpeed;
            Angle = 0;
        }

        public Rectangle Bounds { get; set; }
        public float RotationSpeed { get; set; }
        public float Angle { get; set; }
        //public Direction Direction { get; set; }
        public int Points { get; set; }
        public int Lifes { get; set; }
        //public float DeltaTime { get; set; }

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
            //Raylib.DrawTriangle(
            //    new Vector2(Bounds.X, Bounds.Y + Bounds.Height),//izqierda
            //    new Vector2(Bounds.X + Bounds.Width, Bounds.Y + Bounds.Height),//derecha
            //    new Vector2(Bounds.X + (Bounds.Width/2), Bounds.Y),//punta
            //    Color.White
            //    );
            var l1 = RotatePoint(-(Bounds.Width / 2), (Bounds.Height / 2));
            var l2 = RotatePoint((Bounds.Width / 2), (Bounds.Height / 2));
            var l3 = RotatePoint(0, -(Bounds.Height / 2));
            Raylib.DrawTriangle(
            new Vector2(l1[0], l1[1]),//izqierda
            new Vector2(l2[0], l2[1]),//derecha
            new Vector2(l3[0], l3[1]),//punta
            Color.White
            );
        }

        public void Move(float deltaTime)
        {
            if (Raylib.IsKeyDown(KeyboardKey.Left))
                Angle -= RotationSpeed * deltaTime;
            if (Raylib.IsKeyDown(KeyboardKey.Right))
                Angle += RotationSpeed * deltaTime;
        }

        public float[] RotatePoint(float x, float y)
        {
            var rad = Angle * Math.PI / 180;
            var cos = Math.Cos(rad);
            var sin = Math.Sin(rad);
            var newX = (x * cos - y * sin) + (Bounds.X + (Bounds.Width / 2));
            var newY = (x * sin + y * cos) + (Bounds.Y + (Bounds.Height / 2));
            //SetPositionY((float)newY);
            //SetPositionX((float)newX);
            return new float[2]{ (float)newX, (float)newY};
        }
    }
}
