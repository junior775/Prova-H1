using Microsoft.AspNetCore.Mvc;
using ApiVotacao.Models;
using ApiVotacao.Services;

namespace ApiVotacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatoController : ControllerBase
    {
        private readonly CandidatoService _service;

        public CandidatoController(CandidatoService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Post([FromBody] Candidato candidato)
        {
            var erro = _service.Validar(candidato);
            if (erro != null) return BadRequest(erro);

            _service.Add(candidato);
            return Ok("Candidato adicionado com sucesso.");
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }
    }
}
