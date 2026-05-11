using System.ComponentModel.DataAnnotations;

namespace FrankfurterProxyAPI.DTOs
{
    public class ExchangeRateCreationDTO
    {
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(3, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string BaseCurrency { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(3, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string TargetCurrency { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "El campo {0} debe tener un valor entre {1} y {2}")]
        public decimal Rate { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public DateTime Date { get; set; }
    }
}
