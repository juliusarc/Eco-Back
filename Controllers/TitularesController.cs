using eco_back.Models;
using eco_back.Services;
using Microsoft.AspNetCore.Mvc;

namespace eco_back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TitularesController : ControllerBase
    {
        private readonly ITitularService _titularService;

        public TitularesController(ITitularService titularService)
        {
            _titularService = titularService;
        }

        [HttpGet("{cpf}")]
        public async Task<IActionResult> GetByCpf(string cpf)
        {
            var titular = await _titularService.ObterPorCpfAsync(cpf);
            if (titular == null) return NotFound();
            return Ok(titular);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _titularService.ListarTodosAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Titular titular)
        {
            await _titularService.CriarAsync(titular);
            return CreatedAtAction(nameof(GetByCpf), new { cpf = titular.CPF }, titular);
        }

        [HttpPut("{cpf}")]
        public async Task<IActionResult> Update(string cpf, [FromBody] Titular titular)
        {
            if (cpf != titular.CPF) return BadRequest("CPF não confere.");
            await _titularService.AtualizarAsync(titular);
            return NoContent();
        }

        [HttpDelete("{cpf}")]
        public async Task<IActionResult> Delete(string cpf)
        {
            await _titularService.ExcluirAsync(cpf);
            return NoContent();
        }
    }

}
