using Asteroids;

public class Program
{
    public static void Main(string[] args)
    {
        Game game = new Game(500, 500, "Asteroids", 60);
        game.Run();
    }
}