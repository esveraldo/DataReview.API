using DataReview.API.Contratos;

namespace DataReview.API.Servicos
{
    public interface IAgenteRevisorDados
    {
        /// <summary>
        /// Método para revisar os dados de um cliente utilizando IA. 
        /// Recebe uma requisição com os dados do cliente e retorna um 
        /// resultado da revisão, indicando se os dados são aprovados, 
        /// o nível de risco, problemas encontrados, sugestões de melhoria, 
        /// campos que precisam ser revisados e um resumo da análise.
        /// </summary>
        Task<ResultadoRevisaoIA> Revisar(
                CriarClienteRequisicao requisicao, //Dados do cliente a serem revisados
                CancellationToken cancellationToken //Token para controle de cancelamento da operação
            );
    }
}
