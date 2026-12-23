namespace OrderAPI.DTO
{
    public class OrderRequest
    {
        public int OrderId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public int DeliveryCode { get; set; }
        public int Price { get; set; }
    }
}