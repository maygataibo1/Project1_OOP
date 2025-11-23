using System;

namespace Project1_OOP
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            // Create and run the GameManager MonoGame game
            using var game = new GameManager();
            game.Run();
        }
    }
}
