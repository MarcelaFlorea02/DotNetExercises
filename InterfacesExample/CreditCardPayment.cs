namespace InterfacesExample;

public class CreditCardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"{amount} paid using Credit Card");
    }
}

