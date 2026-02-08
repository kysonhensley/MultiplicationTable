//Kyson Hensley
//RCET2265
//Spring 2026
//MultiplicationTable Program
//https://github.com/kysonhensley/MultiplicationTable.git

namespace MultiplicationTable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int product = 0;
            // variable for size of multiplication table
            int tableSize = 12;
            string userInput = "";

            //ask user for input of size of multiplication table
            Console.WriteLine("Enter the size of the multiplication table or press enter for default size:");
            userInput = Console.ReadLine();
            Console.WriteLine($"You entered: {userInput}");

            // if user pressed enter for default size, userInput = 12 otherwise, convert string input to int and assign to tableSize
            if (string.IsNullOrEmpty(userInput))
            {
                tableSize = 12;
            }
            else
            {
                tableSize = int.Parse(userInput);
            }

            // basic nested loop
            for (int i = 1; i <= tableSize; i++)
            {
                for (int j = 1; j <= tableSize; j++)
                {
                    product = i * j;
                    // pad to align the columns when double digits appear
                    Console.Write(product.ToString().PadLeft(4) + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("Press enter to exit");

            Console.ReadLine();
        }
    }
}
