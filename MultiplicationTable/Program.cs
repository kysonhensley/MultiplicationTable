namespace MultiplicationTable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int product = 0;

            // basic nested loop
            for (int i = 1; i <=3; i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    product = i * j;
                    Console.Write(product + " ");
                }
                Console.WriteLine();
            }

            Console.Read();
        }
    }
}
