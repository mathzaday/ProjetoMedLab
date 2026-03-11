namespace ProjetoMedLab.Models.DTOs
{
    public class ExameDto
    {
        public string NomePaciente{ get; set; }

        public string TipoExame { get; set; }

        public string IdadePaciente { get; set; }

        public DateTime DataRealizacao { get; set; }

        public string Resultado { get; set; }
    }
}