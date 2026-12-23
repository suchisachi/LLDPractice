using OrderAPI.OfferEngine.Interfaces;

namespace OrderAPI.OfferEngine
{
    public class PromotionalDiscount : IDiscount
    {

        public Task<double> ApplyDiscount(int price)
        {
            throw new NotImplementedException();
        }
    }
}
