using System;
using System.Collections.Generic;
using System.Linq;

namespace Hangman
{
    internal class HangmanGame
    {
        //Lista med ord som spelet kan använda
        private List<string> wordList = new List<string> { "Ananas", "programmering", "dator", "Lejon", "spel" };
        private string chosenWord;
        private char[] guessedLetters;
        private int wrongGuesses;
        private const int maxWrongGuesses = 6;

        //Här startar spelet
        public void StartGame()
        {
            Random random = new Random();
            chosenWord = wordList[random.Next(wordList.Count)];
            guessedLetters = new string('_', chosenWord.Length).ToCharArray();
            wrongGuesses = 0;

            //Loopar tills spelaren gissar rätt ord eller når max fel
            while (wrongGuesses < maxWrongGuesses && new string(guessedLetters) != chosenWord)
            {
                Console.WriteLine($"\nOrdet: {new string(guessedLetters)}");
                Console.WriteLine($"Fel gissningar: {wrongGuesses}/{maxWrongGuesses}");
                Console.Write("Gissa en bokstav: ");
                char guess = Console.ReadKey().KeyChar;
                Console.WriteLine();

                CheckGuess(guess);
            }
            //
            if (new string(guessedLetters) == chosenWord)
            {
                Console.WriteLine($"\nGrattis! Du gissade rätt ord: {chosenWord}");
            }
            else
            {
                Console.WriteLine($"\nTyvärr, du förlorade! Ordet var: {chosenWord}");
            }
        }
        //Kontrollerar om gissningen är korrekt
        private void CheckGuess(char guess)
        {
            guess = char.ToLower(guess); //Konvertera till gemen
            bool correct = false;

            //Loopar igenom ordet och kollar om bokstav matchar gissningen
            for (int i = 0; i < chosenWord.Length; i++)
            {
                if (chosenWord[i] == guess)
                {
                    guessedLetters[i] = guess;
                    correct = true;
                }
            }
            //skriver ut resultatet av gissningen - fel eller rätt
            if (!correct)
            {
                wrongGuesses++;
                Console.WriteLine("Fel gissning!");
            }
            else
            {
                Console.WriteLine("Rätt gissning!");
            }
        }
    }
}

