using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrankfurterProxyAPI.Entities
{
    public class ExchangeRate
    {
        public int Id { get; set; }
        [StringLength(3, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string BaseCurrency { get; set; }
        [StringLength(3, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string TargetCurrency { get; set; }
        [Precision(18,4)]
        public decimal Rate { get; set; }
        public DateTime Date { get; set; }
        [ForeignKey("BaseCurrency")]
        public Currency? BaseCurrencyNavigation { get; set; }
        [ForeignKey("TargetCurrency")]
        public Currency? TargetCurrencyNavigation { get; set; }
    }
}
