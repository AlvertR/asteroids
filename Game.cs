using Raylib_cs;

namespace Asteroids
{
    public class Game
    {
        public Game(int width, int height, string name, int fps)
        {
            HeightWindow = height;
            WidthWindow = width;
            NameWindow = name;
            FPS = fps;
        }
        public int HeightWindow { get; private set; }
        public int WidthWindow { get; private set; }
        public string NameWindow { get; private set; } = string.Empty;
        public int FPS { get; set; }
        public float DeltaTime { get; set; } = 0;

        public void Run()
        {
            Raylib.InitWindow(this.WidthWindow, this.HeightWindow, this.NameWindow);
            string BasePath = AppDomain.CurrentDomain.BaseDirectory;
            Raylib.SetTargetFPS(this.FPS);
            while (!Raylib.WindowShouldClose())
            {
                this.DeltaTime = MathF.Min(Raylib.GetFrameTime(), 1f / 30f);
                HandleInput();
                Update();
                Draw();
            }
            Raylib.CloseWindow();
        }

        public void Draw() 
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            Raylib.DrawText("Asteroids", 0, 0, 24, Color.White);
            Raylib.EndDrawing();
        }
        public void Update() { }
        public void HandleInput() { }
    }
}
