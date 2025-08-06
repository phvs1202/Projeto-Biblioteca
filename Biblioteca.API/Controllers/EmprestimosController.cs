using Biblioteca.Application.DTOs;
using Biblioteca.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmprestimosController : ControllerBase
    {
        private readonly IEmprestimoService _service;
        public EmprestimosController(IEmprestimoService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _service.GetByIdAsync(id));

        [HttpGet("usuario/{uid}")]
        public async Task<IActionResult> GetByUsuario(int uid)
            => Ok(await _service.GetByUsuarioAsync(uid));

        [HttpGet("atrasados")]
        public async Task<IActionResult> GetAtrasados()
            => Ok(await _service.GetAtrasadosAsync());

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmprestimoDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("return")]
        public async Task<IActionResult> Return(ReturnEmprestimoDto dto)
            => Ok(await _service.ReturnAsync(dto));
    }
}