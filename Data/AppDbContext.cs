using Microsoft.EntityFrameworkCore;
using ProjetoMedLab.Models;

namespace ProjetoMedLab.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Paciente> Pacientes { get; set; }

        public DbSet<Exame> Exames { get; set; }
    }
}
