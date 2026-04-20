using System;
class NullException : Exception
{
    public NullException(string message): base(message) { }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("Enter your name:");
        string name = Console.ReadLine();

        try {
            if (string.IsNullOrEmpty(name)) {
                throw new NullException("You have to enter a name.");
            }
            Console.WriteLine("Hello, " + name + "!");


        }
        catch(NullException e)
        {
            Console.WriteLine("error message: " + e.Message);
        }

        finally
        {
            Console.WriteLine("Executed");
        }
}
}


