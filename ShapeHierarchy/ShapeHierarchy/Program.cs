//ShapeHierarchy, by Isaiah Wolf
using ShapeHierarchy;

Shape[] shapes = new Shape[]
{
    new Square(5),
    new Circle(5),
    new Cube(5),
    new Sphere(5)
};

foreach (Shape s in shapes)
{
    if (s is TwoDimensionalShape)
    {
        Console.WriteLine(s);
        Console.WriteLine("The area is " + s.Area);
    }
    else if (s is ThreeDimensionalShape threeDimensionalShape)
    {

        Console.WriteLine(s);
        Console.WriteLine("The area is " + threeDimensionalShape.Area);
        Console.WriteLine("The Volume is " + threeDimensionalShape.Volume);
    }
}