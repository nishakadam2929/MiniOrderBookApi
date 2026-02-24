using Microsoft.AspNetCore.Mvc;
using MiniOrderBookApi.Models;
using MiniOrderBookApi.Services;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Order order)
    {
        await _service.CreateOrderAsync(order);
        return Ok("Order Created");
    }

    [HttpGet("{symbol}")]
    public async Task<IActionResult> Get(string symbol)
    {
        var result = await _service.GetOrdersBySymbolAsync(symbol);
        return Ok(result);
    }
}