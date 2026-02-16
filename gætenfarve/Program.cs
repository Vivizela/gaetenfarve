namespace gætenfarve
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome, to the color guessing game.");
            Console.WriteLine("The possible colors are, green, red, blue, violet, yellow and orange.");
            Console.WriteLine("Guess the color within 3 tries. Good luck.");
            
                Random random = new Random();
                int colorNumber = random.Next(1, 6);
            string color = "";
                switch (colorNumber)
                {
                    case 1:
                        color = "green";
                        break;
                    case 2:
                        color = "red";
                        break;
                    case 3:
                        color = "blue";
                        break;
                    case 4:
                    color = "violet";
                        break;
                    case 5:
                    color = "yellow";
                        break;
                    case 6:
                    color = "orange";
                        break;

                }
            for (int i = 0; i < 3; i++)
            {
                string colorGuess = Console.ReadLine();
                if (colorGuess == color)
                {
                    Console.WriteLine("Congratulations, the color is: " + color);
                    break;
                }
                else
                {
                    Console.WriteLine("Sorry, the color is not: " + colorGuess);
                }
                if (i == 2)
                {
                    Console.WriteLine("Sorry, you could not guess the color.");
                }

            }

        }
    }
}
