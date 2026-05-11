namespace FrankfurterProxyAPI.DTOs
{
    public class CurrencyDTO
    {
        public int Id { get; set; }
        public required string Symbol { get; set; }
        public required string Name { get; set; }
    }
}
