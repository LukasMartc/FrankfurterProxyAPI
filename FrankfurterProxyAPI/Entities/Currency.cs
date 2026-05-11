using System.ComponentModel.DataAnnotations;

namespace FrankfurterProxyAPI.Entities
{
    public class Currency
    {
        public int Id { get; set; }
        [StringLength(3, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string Symbol { get; set; }
        [StringLength(100, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string Name { get; set; }
    }
}
