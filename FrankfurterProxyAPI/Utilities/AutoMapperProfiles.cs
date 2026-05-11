using AutoMapper;
using FrankfurterProxyAPI.DTOs;
using FrankfurterProxyAPI.Entities;

namespace FrankfurterProxyAPI.Utilities
{
    public class AutoMapperProfiles: Profile
    {
        public AutoMapperProfiles() 
        {
            CreateMap<Currency, CurrencyDTO>();
            CreateMap<CurrencyCreationDTO, Currency>();

            CreateMap<ExchangeRate, ExchangeRateDTO>();
            CreateMap<ExchangeRateCreationDTO, ExchangeRate>();
        }
    }
}
