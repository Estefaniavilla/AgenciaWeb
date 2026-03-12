using System.ComponentModel.DataAnnotations;

namespace AgenciaWeb.Models
{
    public class Vehiculo
    {
        [Key]
        public int VehiculoID { get; set; }

        [Required]
        public string Modelo { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public int CategoriaID { get; set; }
    }
}