using Exceptions.Classes;

public class Program
{
    public static void Main()
    {
        try
        {
            Circle circle = new Circle(5.0);
            Console.WriteLine(circle.ToString());

            Circle circle1 = new Circle(-3.0);
            Console.WriteLine(circle1.ToString());

            Circle circle2 = new Circle(0.0);
            Console.WriteLine(circle2.ToString());
        }
        catch (InvalidRadiusException ex)
        {
            Console.WriteLine($"Caught an exception: {ex.Message}");
        }

    }
}