using System.ComponentModel.DataAnnotations;

namespace FrankfurterProxyAPI.DTOs
{
    public class CurrencyCreationDTO
    {
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(3, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string Symbol { get; set; }
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string Name { get; set; }
    }
}
