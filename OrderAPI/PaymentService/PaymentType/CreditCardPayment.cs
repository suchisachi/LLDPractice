using OrderAPI.PaymentType.Interfaces;

namespace OrderAPI.PaymentType
{
    public class CreditCardPayment : IPaymentProvider
    {
        public async Task Pay()
        {
            Console.WriteLine("Credit card Payment");
        }
    }
}
