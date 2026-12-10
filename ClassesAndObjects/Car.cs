namespace ClassesAndObjects;

public class Car
{
    //field 
    private string model;

    //property 
    public string Model
    {
        get
        {
            return model;
        }
        set
        {
            model = value;
        }
    }

    //auto-implemented property 
    // public string Model { get; set; }
    public int Speed { get; set; }

    //constructor 
    public Car() { }

    //constructor with parameters 
    public Car(string m, int s)
    {
        Model = m;
        Speed = s;
    }

    public Car(string model) : this(model, 40)
    {
    }

    //method 
    public void AccelerateSpeed(int speedIncrement)
    {
        Speed += speedIncrement;
    }
}

//extension method 
public static class CarExtensions
{
    public static decimal CalculateDistance(this Car car, int timestamp)
    {
        // d = v* t
        return car.Speed * timestamp;
    }
}

