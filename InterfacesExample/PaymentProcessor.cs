namespace InterfacesExample;

public class PaymentProcessor
{
    public void ProcessPayment(IPayment payment, decimal amount)
    {
        payment.Pay(amount);
    }
}

