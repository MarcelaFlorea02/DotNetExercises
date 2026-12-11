namespace InterfacesExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PaymentProcessor paymentProcessor = new PaymentProcessor();

            var paymentv1 =(IPayment) new CreditCardPayment();
            IPayment paymentv2 = new PayPalPayment();

            paymentProcessor.ProcessPayment(paymentv1, 100);
            paymentProcessor.ProcessPayment(paymentv2, 200); 

        }
    }
}
