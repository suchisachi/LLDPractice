namespace PriceCalEngine.Interfaces
{
    public interface IPriceCalEngine
    {
        public Task<int> CalculatePrice();
    }
}
