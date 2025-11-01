using System;


interface Shape
{
    double GetArea();
}


class Circle : Shape
{
    public double Radius;

    public void SetData(double r)
    {
        Radius = r;
    }

    public double GetArea()
    {
        return 3.14 * Radius * Radius;
    }
}


class Rectangle : Shape
{
    public double Length;
    public double Width;

    public void SetData(double l, double w)
    {
        Length = l;
        Width = w;
    }

    public double GetArea()
    {
        return Length * Width;
    }
}


class Square : Shape
{
    public double Side;

    public void SetData(double s)
    {
        Side = s;
    }

    public double GetArea()
    {
        return Side * Side;
    }
}

class Program
{
    public static void Main(string[] args)
    {
        Circle circle = new Circle();
        circle.SetData(5);
        Console.WriteLine("Area of Circle: " + circle.GetArea());

        Rectangle rectangle = new Rectangle();
        rectangle.SetData(4, 6);
        Console.WriteLine("Area of Rectangle: " + rectangle.GetArea());

        Square square = new Square();
        square.SetData(4);
        Console.WriteLine("Area of Square: " + square.GetArea());
    }
}
