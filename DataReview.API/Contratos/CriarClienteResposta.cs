namespace DataReview.API.Contratos
{
    public class CriarClienteResposta
    {
        public bool Salvo { get; set; }
        public int? ClienteId { get; set; }
        public ResultadoRevisaoIA Revisao { get; set; } = new();
    }
}
