namespace OrderAPI.Inventory.Interfaces
{
    public interface IInventoryService
    {
        public Task<bool> IsAvailable(string ProductName, int quantity);
        public Task ReserveProduct(string ProductName, int quantity);
        public Task ReleaseProduct (string ProductName, int quantity);
        
    }
}
