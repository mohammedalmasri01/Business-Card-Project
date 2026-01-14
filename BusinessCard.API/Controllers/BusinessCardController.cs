using Microsoft.AspNetCore.Mvc;
using BusinessCard.Services.IServices;
using BusinessCard.Services.DTOs;
using System.Threading.Tasks;

namespace BusinessCard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusinessCardController : ControllerBase
    {
        private readonly IBusinessCardService _businessCardService;

        public BusinessCardController(IBusinessCardService businessCardService)
        {
            _businessCardService = businessCardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var cards = await _businessCardService.GetAllAsync();
            return Ok(cards);
        }

        [HttpGet("{id:int}", Name = "GetBusinessCardById")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var card = await _businessCardService.GetByIdAsync(id);
            if (card == null) return NotFound(new { message = $"Business card with ID {id} not found." });
            return Ok(card);
        }

        [HttpPost]

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] BusinessCardDetailDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdCard = await _businessCardService.AddAsync(dto);

            
            return CreatedAtRoute(
                routeName: "GetBusinessCardById",
                routeValues: new { id = createdCard.Id },
                value: createdCard
            );
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] BusinessCardDetailDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            dto.Id = id;
            var updatedCard = await _businessCardService.UpdateAsync(dto);
            return Ok(updatedCard);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var existing = await _businessCardService.GetByIdAsync(id);
            if (existing == null) return NotFound(new { message = $"Business card with ID {id} not found." });

            await _businessCardService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("filter")]
        public async Task<IActionResult> Filter([FromQuery] string? name, [FromQuery] string? gender, [FromQuery] string? email, [FromQuery] string? phone)
        {
            var result = await _businessCardService.FilterAsync(name, gender, email, phone);
            return Ok(result);
        }
    }
}
