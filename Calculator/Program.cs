namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();

            Console.WriteLine("Calculator");

            Console.WriteLine($"Addition: {calculator.Add(10, 5)}");
            Console.WriteLine($"Subtraction: {calculator.Subtract(10, 5)}");
            Console.WriteLine($"Multiplication: {calculator.Multiply(10, 5)}");
        }
    }
}
