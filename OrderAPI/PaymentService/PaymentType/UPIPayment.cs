using OrderAPI.PaymentType.Interfaces;

namespace OrderAPI.PaymentType
{
    public class UPIPayment : IPaymentProvider
    {
        public async Task Pay()
        {
            Console.WriteLine("UPI Payment");
        }
    }
}
