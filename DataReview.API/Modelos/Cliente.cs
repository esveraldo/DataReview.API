namespace DataReview.API.Modelos
{
    public class Cliente
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public decimal RendaMensal { get; set; }
        public decimal LimiteCreditoSolicitado { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.Now;
        public bool RevisadoPorIA { get; set; }
        public string? ResumoRevisaoIA { get; set; }

    }
}
