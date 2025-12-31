using System.ComponentModel.Design;

namespace CSarpProgramm3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("The number in the array");
            string numbers = Console.ReadLine();
            string[] input = numbers.Split(" ");
            int smallest = 0;
            for (int i = 0; i < input.Length; i++)
            {
                int n = int.Parse(input[i]);
                if (i == 0 || n < smallest)
                {
                    smallest = n;
                }
            }
            Console.WriteLine("The smllest number is : " + smallest);
        }
    }
}