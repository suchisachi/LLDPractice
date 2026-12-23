using OrderAPI.DTO;

namespace OrderAPI.OrderEngine
{
    public interface IOrderEngine
    {
        public Task CreateOrder(OrderRequest request);
    }
}
