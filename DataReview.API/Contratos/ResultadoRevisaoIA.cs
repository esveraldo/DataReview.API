namespace DataReview.API.Contratos
{
    public class ResultadoRevisaoIA
    {
        public bool Aprovado { get; set; }
        public string NivelRisco { get; set; } = string.Empty;
        public List<string> Problemas { get; set; } = [];
        public List<string> Sugestoes { get; set; } = [];
        public List<string> CamposParaRevisar { get; set; } = [];
        public string Resumo { get; set; } = string.Empty;
    }
}
