namespace DataReview.API.Contratos
{
    public class CriarClienteRequisicao
    {
        public string NomeCompleto { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public decimal RendaMensal { get; set; }
        public decimal LimiteCreditoSolicitado { get; set; }
    }
}
