namespace AbstactisationExample;
//abstract class 
public abstract class Shape
{
    //abstract method 
    public abstract double CalculateArea();

    public void ShowArea()
    {
        Console.WriteLine("Area = " + CalculateArea());
    }
}

