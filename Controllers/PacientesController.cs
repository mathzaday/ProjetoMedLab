using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoMedLab.Data;
using ProjetoMedLab.Models;
using ProjetoMedLab.Models.DTOs;

namespace ProjetoMedLab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PacientesController (AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Paciente>>> GetAll()
        {
            var paciente =  await _context.Pacientes
                .Select(p => new PacienteDto 
                { 
                    Nome = p.Nome,
                    NumeroSus = p.NumeroSus,
                    DataNascimento = p.DataNascimento,
                    Telefone = p.Telefone,
                }).ToListAsync();
            return Ok(paciente);
        }
        [HttpPost]
        public async Task<IActionResult> CreatePaciente(CreatePacienteDto dto)
        {
            var newPaciente = new Paciente
            {
                Nome = dto.Nome,
                NumeroSus = dto.NumeroSus,
                DataNascimento =dto.DataNascimento,
                Telefone = dto.Telefone,
                Exames = dto.Exames,
            };
            _context.Pacientes.Add(newPaciente);
            await _context.SaveChangesAsync();
            return Ok(newPaciente);
        }
    }
}