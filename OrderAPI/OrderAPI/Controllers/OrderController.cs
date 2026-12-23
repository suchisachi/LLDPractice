using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderAPI.DTO;
using OrderAPI.OrderEngine;

namespace OrderAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private IOrderEngine _orderEngine;
        public OrderController(IOrderEngine orderEngine)
        {
            _orderEngine = orderEngine;
            
        }

        [HttpPost]
        public void Order(OrderRequest request)
        {
            _orderEngine.CreateOrder(request);
        }
    }
}
