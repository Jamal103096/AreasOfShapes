using System;

class AreaOfShapes
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Area Calculator ===");
        GetUserInput();
        
    }

    // After research, the formula for area of a circle = π × r²
    public static double CalculateCircleArea(double radius)
    {
        return Math.PI * radius * radius;
    }

    // Triangle formula to find the area = ½ × base × height
    public static double CalculateTriangleArea(double baseLength, double height)
    {
        return 0.5 * baseLength * height;
    }

    // Rectangle formula for the solution to area = length × width
    public static double CalculateRectangleArea(double length, double width)
    {
        return length * width;
    }

    // Square formula to calculate the area = side²
    public static double CalculateSquareArea(double side)
    {
        return side * side;
    }
    //Now that I have all the formulas and examples of the parameters of each shape, I will command user input.
    public static void GetUserInput()
    {
        // User input for circle here
        Console.WriteLine("Enter the radius of the circle: ");
        double radius = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Circle Area: {CalculateCircleArea(radius)}");

        // User input for a triangle here
        Console.WriteLine("Enter the base of the triangle: ");
        double baseLength = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter the height of the triangle: ");
        double height = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Triangle Area: {CalculateTriangleArea(baseLength, height)}");

        // User input for a rectangle here
        Console.WriteLine("Enter the length of the rectangle: ");
        double length = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter the width of the rectangle: ");
        double width = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Rectangle Area: {CalculateRectangleArea(length, width)}");

        // User input for a square here
        Console.WriteLine("Enter the side length of the square: ");
        double side = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Square Area: {CalculateSquareArea(side)}");
        
    }

}


