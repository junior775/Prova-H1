using Microsoft.AspNetCore.Mvc;
using ApiVotacao.Models;
using ApiVotacao.Services;

namespace ApiVotacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VotoController : ControllerBase
    {
        private readonly VotoService _service;

        public VotoController(VotoService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Post([FromBody] Voto voto)
        {
            var erro = _service.Validar(voto);
            if (erro != null) return BadRequest(erro);

            _service.Add(voto);
            return Ok("Voto registrado.");
        }

        [HttpGet("{numeroCandidato}")]
        public IActionResult Get(int numeroCandidato)
        {
            var votos = _service.GetByNumeroCandidato(numeroCandidato);
            return Ok(votos);
        }
    }
}
