namespace VerySimpleCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the first number:");
            double number1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter the second number:");
            double number2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"\nAddition: {number1 + number2}");
            Console.WriteLine($"Subtraction: {number1 - number2}");
            Console.WriteLine($"Multiplication: {number1 * number2}");
            Console.WriteLine($"Division: {number1 / number2}");




        }
    }
}
//Be användaren skriva in två tal (ett i taget).
//Konvertera inmatningen till double.
//Räkna ut och skriv ut resultat för:
//Addition(+)
//Subtraktion(–)
//Multiplikation(*)
//Division(/)
//Visa alla resultat i konsolen.
