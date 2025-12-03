using System.ComponentModel.DataAnnotations;

namespace pruebaC.Application.Dtos
{
    public class CrearClienteDto
    {
        [Required(ErrorMessage ="el nombre es requerido para el registro")]
        public string nombre { get; set; }

        [Range(18, int.MaxValue, ErrorMessage = "La edad para el registro tiene que ser mayor de 18 años")]
        public int edad { get; set; }
    }
}
