namespace OrderAPI.PaymentType.Interfaces
{
    public interface IPaymentProvider
    {
        public Task<bool> Pay(int amount);
    }
}
