namespace FrankfurterProxyAPI.DTOs
{
    public class ExchangeRateDTO
    {
        public int Id { get; set; }
        public required string BaseCurrency { get; set; }
        public required string TargetCurrency { get; set; }
        public decimal Rate { get; set; }
        public DateTime Date { get; set; }
    }
}
