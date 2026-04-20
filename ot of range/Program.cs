using System;
class outofrangeException : Exception
{
    public outofrangeException(string message) : base(message) { }

}

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter a number netween 1 to 100");
        int n = Convert.ToInt32(Console.ReadLine());

        try
        {
            if (n < 1 || n > 100)
            {
                throw new outofrangeException("Number must be between 1 and 100.");
            }
            Console.WriteLine("Valid number.");
        }
        catch (outofrangeException e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
        finally
        {
            Console.WriteLine("Executed");
        }
    }
        
    

}

