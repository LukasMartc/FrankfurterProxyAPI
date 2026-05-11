using FrankfurterProxyAPI.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FrankfurterProxyAPI.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Currency> Currency { get; set; }
        public DbSet<ExchangeRate> ExchangeRates { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ExchangeRate>()
                .HasOne(e => e.BaseCurrencyNavigation)
                .WithMany()
                .HasForeignKey(e => e.BaseCurrency)
                .HasPrincipalKey(c => c.Symbol)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ExchangeRate>()
                .HasOne(e => e.TargetCurrencyNavigation)
                .WithMany()
                .HasForeignKey(e => e.TargetCurrency)
                .HasPrincipalKey(c => c.Symbol)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
