using DataReview.API.Modelos;
using Microsoft.EntityFrameworkCore;

namespace DataReview.API.Dados
{
    public class ContextoAplicacao : DbContext
    {
        public ContextoAplicacao(DbContextOptions<ContextoAplicacao> options) : base(options)
        {

        }

        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<RegistroRevisadoIA> RegistroRevisaoIA => Set<RegistroRevisadoIA>();
    }
}
