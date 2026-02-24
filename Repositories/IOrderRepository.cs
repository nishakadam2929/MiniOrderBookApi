using MiniOrderBookApi.Models;

public interface IOrderRepository
{
    Task AddOrderAsync(Order order);
    Task<List<Order>> GetOrdersBySymbolAsync(string symbol);
}