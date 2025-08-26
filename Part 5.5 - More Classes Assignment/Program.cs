namespace Part_5._5___More_Classes_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Die d1 = new Die();
            Die d2 = new Die();
            string choice = "";
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Dice 1:");
                d1.RollDie();
                d1.DrawRoll();
                Console.WriteLine();
                Console.WriteLine("Dice 2:");
                d2.RollDie();
                d2.DrawRoll();
                Console.WriteLine();
                CheckOutcomes(d1, d2);
                Console.WriteLine();
                if (d1.Roll < d2.Roll)
                {
                    Console.WriteLine("Dice 2 is larger than Dice 1.");
                }
                else if (d1.Roll > d2.Roll)
                {
                    Console.WriteLine("Dice 1 is larger than Dice 2.");
                }
                else
                {
                    Console.WriteLine("Dice 1 and Dice 2 are equal.");
                }
                Console.WriteLine();
                Console.WriteLine("Press 'Q' to quit, or 'R' to reroll");
                Console.Write("Your choice: ");
                choice = Console.ReadLine();
                choice = choice.ToUpper().Trim();
                while (choice != "Q" && choice != "R")
                {
                    Console.Write("Invalid Input. Try again: ");
                    choice = Console.ReadLine();
                    choice = choice.ToUpper().Trim();
                }
                if (choice == "Q")
                {
                    break;
                }
                else if (choice == "R")
                {
                    continue;
                }
            }
        }

        public static void CheckOutcomes(Die d1, Die d2)
        {
            bool outcome = false;
            if (d1.Roll == d2.Roll)
            {
                Console.WriteLine("Doubles!");
                outcome = true;
            }
            if (d1.Roll + d2.Roll == 7)
            {
                Console.WriteLine("The dice have a sum of 7!");
                outcome = true;
            }
            if (d1.Roll + d2.Roll == 2)
            {
                Console.WriteLine("Snake eyes!");
                outcome = true;
            }
            if ((d1.Roll + d2.Roll) % 2 == 0)
            {
                Console.WriteLine("The dice have an even sum!");
                outcome = true;
            }
            if (d1.Roll == d2.Roll + 1 || d1.Roll == d2.Roll - 1)
            {
                Console.WriteLine("The dice are sequential!");
                outcome = true;
            }
            if (!outcome)
            {
                Console.WriteLine("No special outcomes occurred.");
            }
        }
    }
}
