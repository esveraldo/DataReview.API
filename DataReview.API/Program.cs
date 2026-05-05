using DataReview.API.Contratos;
using DataReview.API.Dados;
using DataReview.API.Modelos;
using DataReview.API.Servicos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

//Injeção de dependência do contexto do EF (Banco de dados)
builder.Services.AddDbContext<ContextoAplicacao>(opcoes =>
{
    opcoes.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//Injeção de dependência para o Agente de IA
builder.Services.AddHttpClient<IAgenteRevisorDados, AgenteRevisorDados>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

//Endpoint para cadastro do cliente
app.MapPost("/api/v1/clientes", async (
        [FromBody] CriarClienteRequisicao requisicao,
        [FromServices] ContextoAplicacao banco,
        [FromServices] IAgenteRevisorDados agenteRevisor,
        CancellationToken cancellationToken
    ) =>
{
    var revisao = await agenteRevisor.Revisar(requisicao, cancellationToken);

    banco.RegistroRevisaoIA.Add(new RegistroRevisadoIA
    {
        NomeEntidade = "Cliente",
        Operacao = "Criacao",
        DadosEnviadosJson = JsonSerializer.Serialize(requisicao),
        ResultadoRevisaoJson = JsonSerializer.Serialize(revisao),
        Aprovado = revisao.Aprovado,
        NivelRisco = revisao.NivelRisco
    });

    //Salvar a análise da IA no banco de dados
    await banco.SaveChangesAsync(cancellationToken);

    //Verificar se o cliente não foi aprovado
    if (!revisao.Aprovado)
    {
        return Results.UnprocessableEntity(new CriarClienteResposta
        {
            Salvo = false,
            ClienteId = null,
            Revisao = revisao,
        });
    }

    //Salvar o cliente no banco de dados
    var cliente = new Cliente
    {
        NomeCompleto = requisicao.NomeCompleto,
        Documento = requisicao.Documento,
        Email = requisicao.Email,
        Telefone = requisicao.Telefone,
        Endereco = requisicao.Endereco,
        RendaMensal = requisicao.RendaMensal,
        LimiteCreditoSolicitado = requisicao.LimiteCreditoSolicitado,
        RevisadoPorIA = true,
        ResumoRevisaoIA = revisao.Resumo
    };

    //Cadastrando o cliente
    banco.Clientes.Add(cliente);
    await banco.SaveChangesAsync(cancellationToken);

    //retornar a resposta
    return Results.Ok(new CriarClienteResposta
    {
        Salvo = true,
        ClienteId = cliente.Id,
        Revisao = revisao
    });
});

//Endpoint para consulta do cliente
app.MapGet("/api/v1/clientes/{id:int}", async (
        int id,
        ContextoAplicacao banco,
        CancellationToken cancellation
    ) => {
        var cliente = await banco.Clientes.FirstOrDefaultAsync(c => c.Id == id);

        return Results.Ok(cliente);
    });

//Endpoint para consulta das revisões da IA
app.MapGet("/api/v1/revisoes-ia", async (
        ContextoAplicacao banco,
        CancellationToken cancellation
    ) => {
        var revisoes = await banco.RegistroRevisaoIA
                        .OrderByDescending(r => r.CriadoEm)
                        .ToListAsync(cancellation);

        return Results.Ok(revisoes);
    });


app.Run();
