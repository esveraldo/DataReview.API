namespace DataReview.API.Modelos
{
    public class RegistroRevisadoIA
    {
        public int Id { get; set; }
        public string NomeEntidade { get; set; } = string.Empty;
        public string Operacao { get; set; } = string.Empty;
        public string DadosEnviadosJson { get; set; } = string.Empty;
        public string ResultadoRevisaoJson { get; set; } = string.Empty;
        public bool Aprovado { get; set; }
        public string NivelRisco { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.Now;
    }
}
