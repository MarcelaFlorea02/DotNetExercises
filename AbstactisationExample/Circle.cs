namespace AbstactisationExample;

public class Circle : Shape
{
    private double radius;

    public Circle(double r)
    {
        radius = r;
    }

    //implementation of the abstract class 
    public override double CalculateArea()
    {
        return Math.PI * radius * radius;
    }
}

