using System;

public class TriangleArea
{
    public static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter the base of the triangle: ");
            double baseValue = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter the height of the triangle: ");
            double heightValue = Convert.ToDouble(Console.ReadLine());

            double area = 0.5 * baseValue * heightValue;

            Console.WriteLine($"The area of the triangle is: {area}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter numbers for base and height.");
        }
    }
}
