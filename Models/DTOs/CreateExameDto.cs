namespace ProjetoMedLab.Models.DTOs
{
    public class CreateExameDto
    {
        public int PacienteId { get; set; }

        public string TipoExame { get; set; }

        public DateTime DataRealizacao { get; set; }

        public string Resultado { get; set; }

        public int CustoLaboratorial { get; set; }
    }
}
