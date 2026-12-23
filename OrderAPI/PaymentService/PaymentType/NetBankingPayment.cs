using OrderAPI.PaymentType.Interfaces;

namespace OrderAPI.PaymentType
{
    public class NetBankingPayment : IPaymentProvider
    {
        public async Task Pay()
        {
            Console.WriteLine("Netbanking Payment");
        }
    }
}
