using OrderAPI.DTO;
using




using PriceCalEngine.Interfaces;
using OrderAPI.PaymentType.Interfaces;
using OrderAPI.Inventory.Interfaces;
using NotificationService.Interfaces;

namespace OrderAPI.OrderEngine
{
    public class OrderEngine : IOrderEngine
    {
        private IPriceCalEngine _priceCalEngine;
        private IPaymentProvider _paymentProvider;
        private IInventoryService _inventoryService;

        private INotification _notification;
        public OrderEngine(IPriceCalEngine priceCalEngine, IPaymentProvider paymentProvider, IInventoryService inventoryService,INotification notification)
        {
            _priceCalEngine = priceCalEngine;
            _paymentProvider = paymentProvider;
            _inventoryService = inventoryService;
            _notification = notification;
        }
        public async Task CreateOrder(OrderRequest request)
        {
            OrderResult result = new OrderResult();
            result.OrderId = request.OrderId;

            if (await _inventoryService.IsAvailable(request.ProductName, request.Quantity))
            {
               await  _inventoryService.ReserveProduct(request.ProductName, request.Quantity);
               result.Total = await _priceCalEngine.CalculatePrice();
               bool status = await _paymentProvider.Pay(result.Total);

                if (status)
                {
                    result.Status = "Success";
                    await _notification.SendNotification();
                }
                else
                {
                    result.Status = "Failed";
                    await _inventoryService.ReleaseProduct(request.ProductName);
                }
            }

            
        }
    }
}
