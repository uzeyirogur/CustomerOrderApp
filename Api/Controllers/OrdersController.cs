using Business.DTOs;
using Data.Context;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        //CREATE
        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderCreateDto dto)
        {
            var customer = await _context.Customers.FindAsync(dto.CustomerId);
            if (customer == null)
            {
                return NotFound("Müşteri bulunamadı.");
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = dto.CustomerId,
                OrderNo = dto.OrderNo,
                TotalAmount = dto.TotalAmount,
                Status = (OrderStatus)dto.Status,
                CreatedDate = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return Ok("Sipariş oluşturuldu.");
        }

        //GET ALL
        [HttpGet]
        public async Task<List<Order>> GetAll()
        {
            return await _context.Orders.ToListAsync();
        }

        //UPDATE
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateOrder(Guid id, OrderUpdateDto dto)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound("Sipariş bulunamadı.");
            }
            order.OrderNo = dto.OrderNo;
            order.TotalAmount = dto.TotalAmount;
            order.Status = (OrderStatus)dto.Status;
            await _context.SaveChangesAsync();
            return Ok("Sipariş güncellendi.");
        }

        //DELETE
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            { 
                return NotFound("Sipariş bulunamadı.");
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return Ok("Sipariş silindi.");
        }
    }
}
