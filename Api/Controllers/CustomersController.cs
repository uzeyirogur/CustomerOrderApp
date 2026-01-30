using Business.DTOs;
using Data.Context;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        //Create
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CustomerCreateDto dto)
        {
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                City = dto.City,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            
            _context.Customers.Add(customer);   
            await _context.SaveChangesAsync();

            return Ok("Kullanıcı oluşturuldu.");
        }

        //LİST
        [HttpGet]
        public async Task<List<Customer>> GetAll()
        {
            return await _context.Customers.ToListAsync();
        }

        //ID LIST
        [HttpGet("{id:guid}")]
        public async Task<List<Customer>> GetById(Guid id)
        {             
            return await _context.Customers
                .Where(c => c.Id == id)
                .ToListAsync();
        }
        //UPDATE
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCustomer(Guid id,CustomerUpdateDto dto)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound("Kullanıcı Bulunamadı.");
            }

            customer.FullName = dto.FullName;
            customer.Email = dto.Email;
            customer.Phone = dto.Phone;
            customer.City = dto.City;
            customer.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return Ok(customer);
        }

        //DELETE
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCustomer(Guid id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound("Kullanıcı Bulunamadı.");
            }
            
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return Ok("Kullanıcı Silindi.");
        }
    }
}
