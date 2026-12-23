namespace OrderAPI.DTO
{
    internal class OrderResult
    {
        public int OrderId { get; set; }
        public string Status { get; set; }
        public int Total { get; set; }
    }
}