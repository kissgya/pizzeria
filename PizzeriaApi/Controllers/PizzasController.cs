using PizzeriaApi.Models;
using PizzeriaApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace PizzeriaApi.Controllers
{
    [Route("pizzas")]
    [ApiController]
    public class PizzasController : ControllerBase
    {
        private readonly PizzeriaContext _context;

        public PizzasController(PizzeriaContext context)
        {
            _context = context;
        }

        
        [HttpPost("newPizza")]
        public async Task<IActionResult> NewPizza([FromBody] NewPizzaDto dto)
        {
            try
            {
                
                var parent = await _context.Categories.FindAsync(dto.CategoryId);

                if (parent is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen kategória." });
                }

                var item = new Pizza
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Price = dto.Price,
                    SizeCm = dto.SizeCm,
                    PrepMinutes = dto.PrepMinutes,
                    CategoryId = dto.CategoryId,
                    RegTime = DateTime.Now
                };

                await _context.Pizzas.AddAsync(item);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Felvéve", result = item });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        
        [HttpGet("allPizza")]
        public async Task<IActionResult> AllPizza()
        {
            try
            {
                var items = await _context.Pizzas.ToListAsync();

                if (items.Count == 0)
                {
                    return StatusCode(404, new { message = "Üres a tábla.", result = items });
                }

                return StatusCode(200, new { message = "Lekérdezve", result = items });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        
        [HttpGet("byId")]
        public async Task<IActionResult> PizzaById([FromQuery] Guid id)
        {
            try
            {
                var item = await _context.Pizzas.SingleOrDefaultAsync(e => e.Id == id);

                if (item is null)
                {
                    return StatusCode(404, new { message = "Nincs találat" });
                }

                return StatusCode(200, new { message = "Lekérdezve", result = item });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        
        [HttpPut("update")]
        public async Task<IActionResult> UpdatePizza([FromQuery] Guid id, [FromBody] UpdatePizzaDto dto)
        {
            try
            {
                var item = await _context.Pizzas.FirstOrDefaultAsync(e => e.Id == id);

                if (item is null)
                {
                    return StatusCode(404, new { message = "Nincs találat" });
                }

                
                var parent = await _context.Categories.FindAsync(dto.CategoryId);

                if (parent is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen kategória." });
                }

                item.Name = dto.Name;
                item.Price = dto.Price;
                item.SizeCm = dto.SizeCm;
                item.PrepMinutes = dto.PrepMinutes;
                item.CategoryId = dto.CategoryId;
                _context.Pizzas.Update(item);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Frissítve", result = item });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        
        [HttpDelete("deletePizza")]
        public async Task<IActionResult> DeletePizza([FromQuery] Guid id)
        {
            try
            {
                var item = await _context.Pizzas.FindAsync(id);

                if (item is null)
                {
                    return StatusCode(404, new { message = "Nincs találat" });
                }

                _context.Pizzas.Remove(item);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Törölve", result = item });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }
    }
}