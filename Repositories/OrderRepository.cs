using Microsoft.EntityFrameworkCore;
using MiniOrderBookApi.Data;
using MiniOrderBookApi.Models;
namespace MiniOrderBookApi.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddOrderAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Order>> GetOrdersBySymbolAsync(string symbol)
    {
        return await _context.Orders
            .Where(o => o.Symbol == symbol)
            .ToListAsync();
    }
}