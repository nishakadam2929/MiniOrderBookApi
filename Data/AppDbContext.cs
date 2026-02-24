using Microsoft.EntityFrameworkCore;
using MiniOrderBookApi.Models;

namespace MiniOrderBookApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
}