using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiVinilos.Models;
using ApiVinilos;

namespace ApiVinilos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetProductos([FromQuery] string? buscar, [FromQuery] int? categoriaId)
        {
            var query = _context.Productos.Include(p => p.Categoria).AsQueryable();

            // Filtrar por nombre si el usuario escribe en el buscador
            if (!string.IsNullOrEmpty(buscar))
            {
                query = query.Where(p => p.Nombre.Contains(buscar));
            }

            // Filtrar por categoría si se selecciona un botón
            if (categoriaId.HasValue && categoriaId > 0)
            {
                query = query.Where(p => p.CategoriaId == categoriaId);
            }

            return Ok(await query.ToListAsync());
        }
    }
}