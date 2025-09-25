namespace PyramidBuilder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int userNumber;
            while (!int.TryParse(Console.ReadLine(), out userNumber))
            {
                Console.WriteLine("Du måste välja ett heltal!");
            }

            for (int i = 1; i <= userNumber; i++)
            {
                //Skriva ut mellanslag för att centrera pyramiden
                for (int x = 1; x <= userNumber - i; x++)
                {
                    Console.Write(" ");
                }

                //Skriva ut stjärnor
                for (int n = 1; n <= 2 * i - 1; n++)
                {
                    Console.Write("*");
                }

                //Byt till ny rad
                Console.WriteLine();
            }
        }
    }
}
