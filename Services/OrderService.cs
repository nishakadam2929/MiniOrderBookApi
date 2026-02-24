using MiniOrderBookApi.Models;
using MiniOrderBookApi.Repositories;
using StackExchange.Redis;
using System.Text.Json;


namespace MiniOrderBookApi.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly StackExchange.Redis.IDatabase _redis;

    public OrderService(IOrderRepository repository, IConnectionMultiplexer redis)
    {
        _repository = repository;
        _redis = redis.GetDatabase();
    }

    // CREATE ORDER
    public async Task CreateOrderAsync(MiniOrderBookApi.Models.Order order)
    {
        await _repository.AddOrderAsync(order);

        // Cache Invalidation
        await _redis.KeyDeleteAsync($"orders:{order.Symbol}");
    }

    // GET ORDER BOOK
    public async Task<object> GetOrdersBySymbolAsync(string symbol)
    {
        var cacheKey = $"orders:{symbol}";
        var cached = await _redis.StringGetAsync(cacheKey);

        if (cached.HasValue)
        {
            return JsonSerializer.Deserialize<dynamic>(cached!);
        }

        var orders = await _repository.GetOrdersBySymbolAsync(symbol);

        var buyOrders = orders
            .Where(o => o.Type == "BUY")
            .OrderByDescending(o => o.Price);

        var sellOrders = orders
            .Where(o => o.Type == "SELL")
            .OrderBy(o => o.Price);

        var result = new
        {
            BuyOrders = buyOrders,
            SellOrders = sellOrders
        };

        await _redis.StringSetAsync(
            cacheKey,
            JsonSerializer.Serialize(result),
            TimeSpan.FromSeconds(30));

        return result;
    }
}