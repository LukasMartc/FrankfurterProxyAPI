using AutoMapper;
using FrankfurterProxyAPI.Data;
using FrankfurterProxyAPI.DTOs;
using FrankfurterProxyAPI.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FrankfurterProxyAPI.Controllers
{
    [ApiController]
    [Route("api/currencies")]
    public class CurrenciesController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;

        public CurrenciesController(ApplicationDbContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CurrencyDTO>>> Get()
        {
            try
            {
                var currencies = await context.Currency.ToListAsync();
                return Ok(mapper.Map<IEnumerable<CurrencyDTO>>(currencies));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error crítico en la BD: {ex.Message}");
                return StatusCode(500, "Servicio temporalmente no disponible. No pudimos conectar con la base de datos.");
            }
        }

        [HttpGet("{id:int}", Name = "ObtainCurrency")]
        public async Task<ActionResult<CurrencyDTO>> Get(int id)
        {
            try
            {
                var currency = await context.Currency.FirstOrDefaultAsync(x => x.Id == id);

                if (currency is null)
                {
                    return NotFound($"No se encontró la divisa con el ID {id}");
                }

                return mapper.Map<CurrencyDTO>(currency);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener la divisa {id}: {ex.Message}");
                return StatusCode(500, "Error interno al procesar la solicitud");
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult> Post(CurrencyCreationDTO currencyCreationDTO)
        {
            try
            {
                var exists = await context.Currency.AnyAsync(x => x.Symbol == currencyCreationDTO.Symbol);
                if (exists)
                {
                    return BadRequest($"Ya existe una divisa registrada con el símbolo {currencyCreationDTO.Symbol}");
                }

                var currency = mapper.Map<Currency>(currencyCreationDTO);
                context.Add(currency);
                await context.SaveChangesAsync();
                var currencyDto = mapper.Map<CurrencyDTO>(currency);
                return CreatedAtRoute("ObtainCurrency", new { id = currency.Id }, currencyDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear divisa: {ex.Message}");
                return StatusCode(500, "No se pudo guardar la divisa en la base de datos");
            }
        }

        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<ActionResult> Put(int id, CurrencyUpdateDTO currencyUpdateDTO)
        {
            try
            {
                var currency = await context.Currency.FirstOrDefaultAsync(x => x.Id == id);
                if (currency is null)
                {
                    return NotFound("La divisa que intentas editar no existe");
                }

                currency.Name = currencyUpdateDTO.Name;

                await context.SaveChangesAsync();
                return Ok("Datos actualizados correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar divisa ${id}: {ex.Message}");
                return StatusCode(500, "Error al intentar actualizar los datos");
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var deletedRecords = await context.Currency.Where(x => x.Id == id).ExecuteDeleteAsync();
            
                if (deletedRecords == 0)
                {
                    return NotFound("La divisa que intentas eliminar no existe");
                }

                return Ok("Moneda eliminada correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar divisa {id}: {ex.Message}");
                return StatusCode(500, "No se pudo eliminar la divisa. Verifique que no tenga registros asociados");
            }
        }
    }
}
