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
            Status = GameStatus.Start;
            DeltaTime = 0;
            Player = new Player(200, 200, 40, 60, 180);
        }
        public int HeightWindow { get; private set; }
        public int WidthWindow { get; private set; }
        public string NameWindow { get; private set; }
        public int FPS { get; set; }
        public float DeltaTime { get; set; }
        public GameStatus Status { get; set; }
        public Player Player { get; set; }

        public void Run()
        {
            Raylib.InitWindow(this.WidthWindow, this.HeightWindow, this.NameWindow);
            string BasePath = AppDomain.CurrentDomain.BaseDirectory;
            //string FulPathIcon = Path.Combine(BasePath, "Resources", "logo.png");
            //Image Icon = Raylib.LoadImage(FulPathIcon);
            //Raylib.ImageFormat(ref Icon, PixelFormat.UncompressedR8G8B8A8);
            //Raylib.SetWindowIcon(Icon);
            //Raylib.UnloadImage(Icon);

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
            switch (Status)
            {
                case GameStatus.Start:
                    Raylib.DrawText("Asteroids", 0, 0, 24, Color.White);
                    Raylib.DrawText("Presion S para comenzar", 0, 30, 24, Color.White);
                    break;
                case GameStatus.Playing:
                case GameStatus.Paused:
                    Player.Draw();
                    if(Status == GameStatus.Paused)
                        Raylib.DrawText("Pausa", 0, 0, 34, Color.White);
                    break;
                case GameStatus.GameOver:
                    Raylib.DrawText("Fin del juego", 0, 0, 34, Color.White);
                    Raylib.DrawText("Presion R para volver a jugar", 0, 60, 24, Color.White);
                    break;
                default: 
                    break;
            }
            Raylib.EndDrawing();
        }
        public void Update() 
        {
            switch (Status)
            {
                case GameStatus.Start:
                    break;
                case GameStatus.Playing:
                    Player.Move(DeltaTime);
                    break;
                case GameStatus.Paused:
                    break;
                case GameStatus.GameOver:
                    break;
                default:
                    break;
            }
        }
        public void HandleInput() 
        {
            switch (Status)
            {
                case GameStatus.Start:
                    if (Raylib.IsKeyPressed(KeyboardKey.S))
                        Status = GameStatus.Playing;
                    break;
                case GameStatus.Playing:
                    if (Raylib.IsKeyPressed(KeyboardKey.P))
                        Status = GameStatus.Paused;
                    break;
                case GameStatus.Paused:
                    if (Raylib.IsKeyPressed(KeyboardKey.P))
                        Status = GameStatus.Playing;
                    break;
                case GameStatus.GameOver:
                    //if (Raylib.IsKeyPressed(KeyboardKey.R))
                        //ResetGame();
                    break;
                default:
                    break;
            }
        }
    }
}
