using DataReview.API.Contratos;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace DataReview.API.Servicos
{
    public class AgenteRevisorDados : IAgenteRevisorDados
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AgenteRevisorDados> _logger;

        public AgenteRevisorDados(HttpClient httpClient, IConfiguration configuration, ILogger<AgenteRevisorDados> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ResultadoRevisaoIA> Revisar(CriarClienteRequisicao requisicao, CancellationToken cancellationToken)
        {
            //Ler a chave de integração da API da OpenAI
            var chaveApi = _configuration["OpenAI:ApiKey"];

            //Ler o modelo da integração da API da OpenAI
            var modelo = _configuration["OpenAI:Model"];

            //Ler o prompt de treinamento da integração da API da OpenAI
            var prompt = MontarPrompt(requisicao);

            //Montar o corpo da requisição
            var corpo = new
            {
                model = modelo, //Modelo do ChatGPT a ser utilizado
                input = new object[]
                {
                    new
                    {
                        role = "system", //Define o papel do agente
                        content = """
                            Você é um agente revisor de dados antes de gravação em um sistema corporativo.
                            Sua função:
                                - Identificar dados inconsistentes;
                                - Apontar riscos;
                                - Sugerir correções;
                                - Decidir se o cadastro pode ser salvo automaticamente.
                            Regras:
                                - Não invente dados;
                                - Não aprove se houver inconsistências crítica;
                                - Seja conservador;
                                - Retorne somente JSON válido;
                                - Use os termos: baixo, medio ou alto para nível de risco.
                        """
                    },
                    new
                    {
                        role = "user", //Define o papel do usuário
                        content = prompt
                    }
                },
                text = new
                {
                    format = new
                    {
                        type = "json_schema",
                        name = "resultado_revisao_ia",
                        schema = new
                        {
                            type = "object",
                            additionalProperties = false,
                            properties = new
                            {
                                aprovado = new { type = "boolean" },
                                nivelRisco = new
                                {
                                    type = "string",
                                    @enum = new[] { "baixo", "medio", "alto" }
                                },
                                problemas = new
                                {
                                    type = "array",
                                    items = new { type = "string" }
                                },
                                sugestoes = new
                                {
                                    type = "array",
                                    items = new { type = "string" }
                                },
                                camposParaRevisar = new
                                {
                                    type = "array",
                                    items = new { type = "string" }
                                },
                                resumo = new { type = "string" }
                            },
                            required = new[]
                            {
                                "aprovado",
                                "nivelRisco",
                                "problemas",
                                "sugestoes",
                                "camposParaRevisar",
                                "resumo"
                            }
                        }
                    }
                }
            };

            //Configurando a chamada para a API da OpenAI
            using var mensagemHttp = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");

            //Configurando o TOKEN de autenticação para a API da OpenAI
            mensagemHttp.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chaveApi);

            //Configurando o formato dos dados que serão enviados e recebidos
            mensagemHttp.Content = new StringContent(
                    JsonSerializer.Serialize(corpo),
                    Encoding.UTF8,
                    "application/json"
                );

            //Executando e capturando a resposta da API
            using var respostaHttp = await _httpClient.SendAsync(mensagemHttp, cancellationToken);

            //Lendo o JSON obtido na resposta
            var jsonResposta = await respostaHttp.Content.ReadAsStringAsync(cancellationToken);

            //Verificando se a resposta obteve erro
            if (!respostaHttp.IsSuccessStatusCode)
            {
                _logger.LogError(
                        "Erro ao chamar OpenAI. Status: {StatusCode}. Corpo: {Corpo}",
                        respostaHttp.StatusCode,
                        jsonResposta
                    );

                throw new InvalidOperationException("Erro ao revisar dados com IA.");
            }

            //Extrair o texto da resposta
            var textoResultado = ExtrairTextoDaResposta(jsonResposta);

            var opcoesJson = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            //Deserializando o JSON obtido no texto da resposta
            var resultado = JsonSerializer.Deserialize<ResultadoRevisaoIA>(
                    textoResultado,
                    opcoesJson
                );

            //Retornar os dados e caso não haja resposta iremos retornar um resultado padrão
            return resultado ?? new ResultadoRevisaoIA
            {
                Aprovado = false,
                NivelRisco = "alto",
                Problemas = ["Não foi possível interpretar a resposta da IA."],
                Sugestoes = ["Enviar cadastro para revisão manual."],
                CamposParaRevisar = ["desconhecido"],
                Resumo = "Falha ao interpretar revisão da IA"
            };
        }

        private static string MontarPrompt(CriarClienteRequisicao requisicao)
        {
            return $$"""
                    Revise os dados abaixo antes de permitir o cadastro do cliente.

                    Dados recebidos:

                    Nome completo: {{requisicao.NomeCompleto}}
                    Documento: {{requisicao.Documento}}
                    Email: {{requisicao.Email}}
                    Telefone: {{requisicao.Telefone}}
                    Endereço: {{requisicao.Endereco}}
                    Renda mensal: {{requisicao.RendaMensal}}
                    Limite de crédito solicitado: {{requisicao.LimiteCreditoSolicitado}}

                    Critérios de análise:

                    1. Verifique se os campos importantes parecem vazios ou incompletos.
                    2. verifique se o email, telefone e documento parecem plausíveis.
                    3. Verifique se o limite solicitado parece cincompatível com a renda.
                    4. Aponte risco alto se o limite solicitado for muito maior que a renda.
                    5. Aprove somente se os dados estiverem coerentes.

                    Retorne somente JSON no formato solicitado.
                """;
        }

        private static string ExtrairTextoDaResposta(string jsonResposta)
        {
            using var documento = JsonDocument.Parse(jsonResposta);

            var raiz = documento.RootElement;

            if (!raiz.TryGetProperty("output", out var listaSaida))
            {
                throw new InvalidOperationException("Resposta da OpenAI não contém output.");
            }

            foreach (var itemSaida in listaSaida.EnumerateArray())
            {
                if (!itemSaida.TryGetProperty("content", out var listaConteudo))
                {
                    continue;
                }

                foreach (var itemConteudo in listaConteudo.EnumerateArray())
                {
                    if (itemConteudo.TryGetProperty("text", out var texto))
                    {
                        return texto.GetString() ?? "";
                    }
                }
            }

            throw new InvalidOperationException("Resposta da OpenAI não contém texto.");
        }
    }
}
