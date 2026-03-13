using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PF_Q2_32E1_Mendoza_Jerome.Models;
using PF_Q2_32E1_Mendoza_Jerome.Data;

namespace PF_Q2_32E1_Mendoza_Jerome.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<CustomerOrderModel>>> GetOrders()
        {
            var orders = await _context.Database.SqlQuery<CustomerOrderModel>(
                (FormattableString)$@"SELECT
                    c.Name AS CustomerName,
                    o.Product,
                    o.Price
                  FROM Customers c
                  INNER JOIN Orders o
                  ON c.Id = o.CustomerId"
            ).ToListAsync();
            return Ok(orders);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            var rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                @"INSERT INTO Orders (CustomerId, Product, Price)
                  VALUES ({0}, {1}, {2})",
                request.CustomerId, request.Product, request.Price
            );

            return Ok(new
            {
                message = "Order created successfully",
                rowsAffected
            });
        }
    }
}
