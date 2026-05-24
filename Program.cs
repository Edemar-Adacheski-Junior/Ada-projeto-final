using Microsoft.OpenApi;
using SecureFileCloud.Configuracoes;
using SecureFileCloud.Middlewares;
using SecureFileCloud.Repositorios;
using SecureFileCloud.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.Configure<SegurancaOptions>(builder.Configuration.GetSection("Seguranca"));
builder.Services.Configure<ArmazenamentoOptions>(builder.Configuration.GetSection("Armazenamento"));
builder.Services.Configure<CorsAplicacaoOptions>(builder.Configuration.GetSection("Cors"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SecureFile Cloud API",
        Version = "v1",
        Description = "API para upload e download seguro de arquivos com auditoria e validacao por token."
    });

    options.AddSecurityDefinition("TokenAcesso", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        Name = "X-Token-Acesso",
        In = ParameterLocation.Header,
        Description = "Informe o token configurado no appsettings.json. Valor padrao: secure-file-cloud-token"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("TokenAcesso", document)] = new List<string>()
    });
});

builder.Services.AddSingleton<IRepositorioArquivos, RepositorioArquivosEmMemoria>();
builder.Services.AddSingleton<INomeSeguroService, NomeSeguroComGuidService>();
builder.Services.AddScoped<IArmazenamentoArquivoService, ArmazenamentoArquivoService>();

var origemPermitida = builder.Configuration.GetValue<string>("Cors:OrigemPermitida")
    ?? "https://localhost:7001";

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsSeguro", policy =>
    {
        policy
            .WithOrigins(origemPermitida)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "SecureFile Cloud API v1");
        options.DocumentTitle = "SecureFile Cloud - Swagger";
        options.EnablePersistAuthorization();
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("CorsSeguro");

// Este middleware funciona como o radar global do sistema: mede tempo e bloqueia excesso de tamanho.
app.UseMiddleware<AuditoriaDeTrafegoMiddleware>();

app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    mensagem = "SecureFile Cloud ativo.",
    envio = "POST /arquivo/enviar",
    download = "GET /arquivo/baixar/{id:guid}",
    listagem = "GET /arquivo"
}));

app.Run();
