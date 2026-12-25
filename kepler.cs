using System;

class Program
{
    static void Main()
    {
        Random random = new Random();
        int score = 0;
        int rounds = 5;

        Console.WriteLine("Welcome to the Number Guessing Game!");

        for (int round = 1; round <= rounds; round++)
        {
            int secretNumber = random.Next(1, 11);
            int attempts = 3;
            bool guessedCorrectly = false;

            Console.WriteLine($"\nRound {round}: Guess a number from 1 to 10.");

            while (attempts > 0 && !guessedCorrectly)
            {
                Console.Write("Your guess: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int guess))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                if (guess == secretNumber)
                {
                    Console.WriteLine("Correct! You earned one point.");
                    score++;
                    guessedCorrectly = true;
                }
                else if (guess < secretNumber)
                {
                    Console.WriteLine("Too low!");
                    attempts--;
                }
                else
                {
                    Console.WriteLine("Too high!");
                    attempts--;
                }
            }

            if (!guessedCorrectly)
            {
                Console.WriteLine($"No attempts left. The number was {secretNumber}.");
            }
        }

        Console.WriteLine($"\nGame over! Your score: {score}/{rounds}");
        Console.WriteLine("Thanks for playig!");
    }
}
