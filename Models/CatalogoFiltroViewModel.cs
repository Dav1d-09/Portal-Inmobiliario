using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PortalInmobiliario.Models
{
    public class CatalogoFiltroViewModel
    {
        public string? Ciudad { get; set; }
        public string? Tipo { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio mínimo no puede ser negativo")]
        public decimal? PrecioMin { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio máximo no puede ser negativo")]
        public decimal? PrecioMax { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Los dormitorios no pueden ser negativos")]
        public int? Dormitorios { get; set; }

        // Resultados paginados
        public int PaginaActual { get; set; } = 1;
        public int TotalPaginas { get; set; }

        public List<Inmueble> Resultados { get; set; } = new List<Inmueble>();
    }
}
