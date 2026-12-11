namespace PolymorphismExample;
//overload
public class Calculator
{
    //add two integers 
    public int Add(int a, int b)
    {
        return a + b;
    }

    //add three integers 
    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    //add two doubles 
    public double Add(double a, double b)
    {
        return a + b;
    }
}

