namespace MiniOrderBookApi.Services;


public interface IOrderService
{
    Task CreateOrderAsync(MiniOrderBookApi.Models.Order order);
    Task<object> GetOrdersBySymbolAsync(string symbol);
}