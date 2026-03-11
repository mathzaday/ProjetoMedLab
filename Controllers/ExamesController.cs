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
    public class ExamesController : ControllerBase
    {
        private readonly AppDbContext _context;
        
        public ExamesController (AppDbContext context)
        {
            _context = context;
        }
        private static int CalcularIdade(DateTime DataNascimento)
        {
            var hoje = DateTime.Today;
            int idade = hoje.Year - DataNascimento.Year;
           
            return idade;
        }
        [HttpGet]
        public async Task<ActionResult<List<Exame>>> GetAll()
        {
            var exames = await _context.Exames
                .Select(e => new ExameDto
                {
                   NomePaciente = e.Paciente.Nome,
                   TipoExame = e.TipoExame,
                   IdadePaciente = $"{CalcularIdade(e.Paciente.DataNascimento)} Anos",
                   DataRealizacao = e.DataRealizacao,
                   Resultado = e.Resultado,
                }).ToListAsync(); 
            return Ok(exames);
        }
        [HttpPost]
        public async Task<IActionResult> CreateExame(CreateExameDto dto)
        {
            var newExames = new Exame
            {
                PacienteId = dto.PacienteId,
                TipoExame = dto.TipoExame,
                DataRealizacao = dto.DataRealizacao,
                Resultado = dto.Resultado,
                CustoLaboratorial = dto.CustoLaboratorial
            };
            _context.Exames.Add(newExames);
            await _context.SaveChangesAsync();
            return Ok(newExames);
        }
    }
}