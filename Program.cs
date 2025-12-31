using ClassicGames.Console;
using ClassicGames.Engine;
using ClassicGames.Games;

namespace ClassicGames.Console.HuntTheWumpus;

class Program
{
    static void Main(string[] args)
    {
        var runner = new HuntTheWumpusRunner();
        runner.Run();
    }
}

class HuntTheWumpusRunner : ConsoleGameRunner
{
    protected override GameEngine CreateGame()
    {
        return HuntTheWumpusGame.CreateGame();
    }
}
