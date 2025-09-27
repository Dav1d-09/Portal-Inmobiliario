using System.ComponentModel.DataAnnotations;

namespace PortalInmobiliario.Models
{
    public class Inmueble
    {
        public int Id { get; set; }

        [Required]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        public string Titulo { get; set; } = string.Empty;

        public string? Imagen { get; set; }

        [Required]
        public string Tipo { get; set; } = string.Empty; // Departamento, Casa, etc.

        [Required]
        public string Ciudad { get; set; } = string.Empty;

        public string Direccion { get; set; } = string.Empty;

        public int Dormitorios { get; set; }
        public int Banos { get; set; }

        [Range(1, int.MaxValue)]
        public int MetrosCuadrados { get; set; }

        [Range(1, double.MaxValue)]
        public decimal Precio { get; set; }

        public bool Activo { get; set; }
    }
}
