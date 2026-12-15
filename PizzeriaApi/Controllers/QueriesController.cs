using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PizzeriaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace PizzeriaApi.Controllers
{
    [Route("queries")]
    [ApiController]
    public class QueriesController : ControllerBase
    {
        private readonly PizzeriaContext _context;

        public QueriesController(PizzeriaContext context)
        {
            _context = context;
        }

        
        [HttpGet("allCategoriesWithPizzas")]
        public async Task<IActionResult> AllCategoriesWithPizzas()
        {
            try
            {
                var result = await _context.Categories
                    .Include(p => p.Pizzas)
                    .ToListAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        [HttpGet("allPizzasWithCategory")]
        public async Task<IActionResult> AllPizzasWithCategory()
        {
            try
            {
                var result = await _context.Pizzas
                    .Join(_context.Categories,
                        c => c.CategoryId,
                        p => p.Id,
                        (c, p) => new { c.Name, c.CategoryId, Category = p.Name })
                    .ToListAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        [HttpGet("pizzasOfCategory")]
        public async Task<IActionResult> PizzasOfCategory([FromQuery] Guid categoryId)
        {
            try
            {
                var result = await _context.Categories
                    .Include(p => p.Pizzas)
                    .Where(p => p.Id == categoryId)
                    .FirstOrDefaultAsync();

                if (result is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen kategória." });
                }

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        [HttpGet("pizzaCountByCategory")]
        public async Task<IActionResult> PizzaCountByCategory()
        {
            try
            {
                var result = await _context.Categories
                    .Select(p => new { p.Name, Darab = p.Pizzas.Count() })
                    .OrderByDescending(x => x.Darab)
                    .ThenBy(x => x.Name)
                    .ToListAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }
    }
}
