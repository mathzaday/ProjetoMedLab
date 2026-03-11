namespace ProjetoMedLab.Models.DTOs
{
    public class CreatePacienteDto
    {
        public string Nome { get; set; }

        public int NumeroSus { get; set; }

        public DateTime DataNascimento { get; set; }

        public int Telefone { get; set; }

        public List<Exame>? Exames { get; set; }
    }
}
