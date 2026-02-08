namespace MultiplicationTable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int product = 0;
            // variable for size of multiplication table
            int tableSize = 12;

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

            Console.Read();
        }
    }
}
