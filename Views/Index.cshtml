using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;
using System.Linq;
using System.Threading.Tasks;

namespace PortalInmobiliario.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 5;

        public CatalogoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(CatalogoFiltroViewModel filtros, int pagina = 1)
        {
            // Query base: solo inmuebles activos
            var query = _context.Inmuebles
                                .Where(i => i.Activo)
                                .AsQueryable();

            // Filtros
            if (!string.IsNullOrEmpty(filtros.Ciudad))
                query = query.Where(i => i.Ciudad.Contains(filtros.Ciudad));

            if (!string.IsNullOrEmpty(filtros.Tipo))
                query = query.Where(i => i.Tipo.Contains(filtros.Tipo));

            if (filtros.PrecioMin.HasValue)
                query = query.Where(i => i.Precio >= filtros.PrecioMin.Value);

            if (filtros.PrecioMax.HasValue)
                query = query.Where(i => i.Precio <= filtros.PrecioMax.Value);

            if (filtros.Dormitorios.HasValue)
                query = query.Where(i => i.Dormitorios >= filtros.Dormitorios.Value);

            // Validación extra: coherencia precios
            if (filtros.PrecioMin.HasValue && filtros.PrecioMax.HasValue &&
                filtros.PrecioMin > filtros.PrecioMax)
            {
                ModelState.AddModelError("", "El precio mínimo no puede ser mayor que el máximo.");
            }

            // Paginación
            var totalRegistros = await query.CountAsync();
            var inmuebles = await query
                .OrderBy(i => i.Precio)
                .Skip((pagina - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            filtros.Resultados = inmuebles;
            filtros.PaginaActual = pagina;
            filtros.TotalPaginas = (int)System.Math.Ceiling(totalRegistros / (double)PageSize);

            return View(filtros);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var inmueble = await _context.Inmuebles.FirstOrDefaultAsync(i => i.Id == id);
            if (inmueble == null)
                return NotFound();

            return View(inmueble);
        }
    }
}
