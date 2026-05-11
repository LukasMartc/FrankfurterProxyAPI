using System.ComponentModel.DataAnnotations;

namespace FrankfurterProxyAPI.DTOs
{
    public class CurrencyUpdateDTO
    {
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string Name { get; set; }
    }
}
