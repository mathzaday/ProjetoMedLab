namespace ProjetoMedLab.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public int NumeroSus { get; set; }

        public DateTime DataNascimento { get; set; }

        public int Telefone { get; set; }

        public List<Exame> Exames { get; set; }
    }
    public class Exame
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }


        public string TipoExame { get; set; }

        public DateTime DataRealizacao { get; set; }

        public string Resultado { get; set; }

        public int CustoLaboratorial { get; set; }
    }
}
