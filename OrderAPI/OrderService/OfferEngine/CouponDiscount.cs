using OrderAPI.OfferEngine.Interfaces;

namespace OrderAPI.OfferEngine
{
    public class CouponDiscount : IDiscount
    {
        private int discount = 10;
        public async Task<double> ApplyDiscount(int price)
        {
           double finalPrice =  price - (discount * 0.01);
           return finalPrice;
        }
    }
}

