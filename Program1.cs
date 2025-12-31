namespace CSharpProgram11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter First number");
            float num1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter Second number");
            float num2 = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter Third number");
            float num3 = float.Parse(Console.ReadLine());
            float average = num1 + num2 + num3 / 3;
            Console.WriteLine("The average of these numbers is" + average);


        }
    }
}
