using System;

namespace Hangman
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen till Hänga Gubbe!");
            Console.WriteLine("---------------------------");

            // Skapar en ny instans
            HangmanGame game = new HangmanGame();
            game.StartGame();

            Console.WriteLine("\nTack för att du spelade!");
        }
    }
}
