using System;
using System.Linq.Expressions;

class InvalidNumberException : Exception
{
    public InvalidNumberException(string message) : base(message) { }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("Enter Number");
        int number = Convert.ToInt32(Console.ReadLine());
        try
        {
            if (number < 0)
            {
                throw new InvalidNumberException("Negative numbers are not allowed.");

            }
            Console.WriteLine("Valid number.");
        }



        catch (InvalidNumberException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Executed");
        }
    }
}