namespace OrderAPI.OfferEngine.Interfaces
{
    public interface IDiscount
    {
        public Task<double> ApplyDiscount(int price);
    }
}
