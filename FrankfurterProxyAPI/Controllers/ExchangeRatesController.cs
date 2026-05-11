using AutoMapper;
using FrankfurterProxyAPI.Data;
using FrankfurterProxyAPI.DTOs;
using FrankfurterProxyAPI.Entities;
using FrankfurterProxyAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FrankfurterProxyAPI.Controllers
{
    [ApiController]
    [Route("rates")]
    public class ExchangeRatesController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;
        private readonly FrankfurterService frankfurterService;

        public ExchangeRatesController(ApplicationDbContext context, IMapper mapper, FrankfurterService frankfurterService)
        {
            this.context = context;
            this.mapper = mapper;
            this.frankfurterService = frankfurterService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExchangeRateDTO>>> Get()
        {
            try
            {
                var rates = await context.ExchangeRates.ToListAsync();
                return Ok(mapper.Map<IEnumerable<ExchangeRateDTO>>(rates));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al consultar tasas: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al consultar los datos");
            }
        }

        [HttpGet("{id:int}", Name = "ObtainRate")]
        public async Task<ActionResult<ExchangeRateDTO>> Get(int id)
        {
            try
            {
                var rate = await context.ExchangeRates.FirstOrDefaultAsync(x => x.Id == id);
                if (rate is null)
                {
                    return NotFound($"No se encontró la tasa con ID {id}");
                }

                return mapper.Map<ExchangeRateDTO>(rate);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al consultar tasas: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al consultar los datos");
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult> Post(ExchangeRateCreationDTO exchangeRateCreationDTO)
        {
            try
            {
                var baseExists = await context.Currency.AnyAsync(c => c.Symbol == exchangeRateCreationDTO.BaseCurrency);
                var targetExists = await context.Currency.AnyAsync(c => c.Symbol == exchangeRateCreationDTO.TargetCurrency);

                if (!baseExists || !targetExists)
                {
                    return BadRequest("La moneda base o destino no están registradas");
                }

                var newRate = mapper.Map<ExchangeRate>(exchangeRateCreationDTO);
                context.Add(newRate);
                await context.SaveChangesAsync();
                var exchangeRateDto = mapper.Map<ExchangeRateDTO>(newRate);
                return CreatedAtRoute("ObtainRate", new { id = newRate.Id }, exchangeRateDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear/sincronizar tasa: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al intentar guardar los datos");
            }
        }

        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<ActionResult> Put(int id, ExchangeRateCreationDTO exchangeRateCreationDTO)
        {
            try
            {
                var rateDB = await context.ExchangeRates.FirstOrDefaultAsync(x => x.Id == id);
                if (rateDB is null)
                {
                    return NotFound($"No se encontró la tasa con ID {id}");
                }

                var baseExists = await context.Currency.AnyAsync(c => c.Symbol == exchangeRateCreationDTO.BaseCurrency);
                var targetExists = await context.Currency.AnyAsync(c => c.Symbol == exchangeRateCreationDTO.TargetCurrency);

                if (!baseExists || !targetExists)
                {
                    return BadRequest("La moneda base o destino no están registradas");
                }

                mapper.Map(exchangeRateCreationDTO, rateDB);
                await context.SaveChangesAsync();
                return Ok("Tasa actualizada correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar tasa: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al intentar actualizar los datos");
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var deletedRecords = await context.ExchangeRates.Where(x => x.Id == id).ExecuteDeleteAsync();
                if (deletedRecords == 0)
                {
                    return NotFound($"No se encontró la tasa con ID {id}");
                }

                return Ok("Tasa eliminada correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar tasa: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al intentar eliminar los datos");
            }
        }

        [HttpGet("currency/{baseCurrency}")]
        public async Task<ActionResult<IEnumerable<ExchangeRateDTO>>> GetByBase(string baseCurrency)
        {
            try
            {
                var rates = await context.ExchangeRates
                    .Where(x => x.BaseCurrency == baseCurrency)
                    .ToListAsync();

                return Ok(mapper.Map<IEnumerable<ExchangeRateDTO>>(rates));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al buscar tasas por moneda base: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al consultar los datos");
            }
        }

        [HttpPut("currency/{baseCurrency}")]
        [Authorize]
        public async Task<ActionResult> UpdateByBase(string baseCurrency, ExchangeRateCreationDTO exchangeRateCreationDTO)
        {
            try
            {
                var rates = await context.ExchangeRates
                    .Where(x => x.BaseCurrency == baseCurrency)
                    .ToListAsync();

                if (!rates.Any())
                {
                    return NotFound($"No se encontraron tasas para la moneda base {baseCurrency}");
                }

                foreach (var rate in rates)
                {
                    mapper.Map(exchangeRateCreationDTO, rate);
                }

                await context.SaveChangesAsync();
                return Ok($"Se actualizaron todas las tasas con moneda base {baseCurrency} correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar tasas masivamente: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al intentar actualizar los datos");
            }
        }

        [HttpDelete("currency/{baseCurrency}")]
        [Authorize]
        public async Task<ActionResult> DeleteByBase(string baseCurrency)
        {
            try
            {
                var deletedRecords = await context.ExchangeRates
                    .Where(x => x.BaseCurrency == baseCurrency)
                    .ExecuteDeleteAsync();

                if (deletedRecords == 0)
                {
                    return NotFound($"No se encontraron tasas para la moneda base {baseCurrency}");
                }

                return Ok($"Se han eliminado {deletedRecords} registros asociados a la moneda base {baseCurrency}");
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Error al eliminar tasas masivamente: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al intentar eliminar los datos");
            }
        }

        [HttpGet("average")]
        public async Task<ActionResult> GetAverage(
            [FromQuery] string baseCurrency,
            [FromQuery] string targetCurrency,
            [FromQuery] DateTime start,
            [FromQuery] DateTime end)
        {
            try
            {
                var query = context.ExchangeRates
                    .Where(x => x.BaseCurrency == baseCurrency &&
                                x.TargetCurrency == targetCurrency &&
                                x.Date >= start && x.Date <= end);

                if (!await query.AnyAsync())
                {
                    return NotFound("No se encontraron tasas para el período y las monedas especificadas.");
                }

                var average = await query.AverageAsync(x => x.Rate);

                return Ok(new
                {
                    BaseCurrency = baseCurrency,
                    TargetCurrency = targetCurrency,
                    StartDate = start.ToString("yyyy-MM-dd"),
                    EndDate = end.ToString("yyyy-MM-dd"),
                    AverageRate = Math.Round(average, 4)
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al calcular promedio: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al procesar los cálculos.");
            }
        }

        [HttpGet("minmax")]
        public async Task<ActionResult> GetMinMax(
            [FromQuery] string baseCurrency,
            [FromQuery] string targetCurrency,
            [FromQuery] DateTime start,
            [FromQuery] DateTime end)
        {
            try
            {
                var query = context.ExchangeRates
                    .Where(x => x.BaseCurrency == baseCurrency &&
                                x.TargetCurrency == targetCurrency &&
                                x.Date >= start && x.Date <= end);

                if (!await query.AnyAsync())
                {
                    return NotFound("No se encontraron tasas para el período y las monedas especificadas.");
                }

                var min = await query.MinAsync(x => x.Rate);
                var max = await query.MaxAsync(x => x.Rate);

                return Ok(new
                {
                    BaseCurrency = baseCurrency,
                    TargetCurrency = targetCurrency,
                    StartDate = start.ToString("yyyy-MM-dd"),
                    EndDate = end.ToString("yyyy-MM-dd"),
                    MinRate = min,
                    MaxRate = max
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al calcular valores mínimos y máximos: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al procesar los cálculos.");
            }
        }

        [HttpPost("sync")]
        [Authorize]
        public async Task<ActionResult> SyncWithFrankfurter()
        {
            try
            {
                var response = await frankfurterService.GetLatestRatesAsync();
                if (response == null)
                {
                    return StatusCode(500, "Error al conectar con la API de Frankfurter.");
                }
              
                var existingCurrencies = await context.Currency.Select(c => c.Symbol).ToListAsync();
                string baseCurrency = response.Base;

                if (!existingCurrencies.Contains(baseCurrency))
                {
                    return BadRequest($"La moneda base '{baseCurrency}' que trae la API no está registrada en tu sistema.");
                }

                int guardados = 0;
                DateTime rateDate = DateTime.Parse(response.Date);

                foreach (var rateEntry in response.Rates)
                {
                    if (!existingCurrencies.Contains(rateEntry.Key)) continue;

                    var existe = await context.ExchangeRates.AnyAsync(r =>
                        r.BaseCurrency == baseCurrency &&
                        r.TargetCurrency == rateEntry.Key &&
                        r.Date == rateDate);

                    if (!existe)
                    {
                        context.ExchangeRates.Add(new ExchangeRate
                        {
                            BaseCurrency = baseCurrency,
                            TargetCurrency = rateEntry.Key,
                            Rate = rateEntry.Value,
                            Date = rateDate
                        });
                        guardados++;
                    }
                }

                await context.SaveChangesAsync();
                return Ok($"Sincronización exitosa. Se guardaron {guardados} nuevos registros");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al sincronizar tasas: {ex.Message}");
                return StatusCode(500, "Ocurrió un error interno al intentar sincronizar los datos");
            }
        }
    }
}
