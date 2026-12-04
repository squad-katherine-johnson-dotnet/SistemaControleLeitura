using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SistemaControleLeitura.Api.Handlers;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Application.Services;
using SistemaControleLeitura.Domain.Interfaces;
using SistemaControleLeitura.Infrastructure.Data;
using SistemaControleLeitura.Infrastructure.Repositories;
using SistemaControleLeitura.Infrastructure.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options => {
        options.InvalidModelStateResponseFactory = context => {

            var mensagens = context.ModelState
                .Where(entrada => entrada.Value?.Errors.Count > 0)
                .SelectMany(entrada => entrada.Value!.Errors)
                .Select(erro => string.IsNullOrWhiteSpace(erro.ErrorMessage)
                    ? "O valor informado é inválido."
                    : erro.ErrorMessage)
                .Distinct();

            var resposta = new RespostaDto<object> {
                Sucesso = false,
                Mensagem = string.Join(" ", mensagens),
                Dados = null
            };

            return new BadRequestObjectResult(resposta);
        };
    });

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => {
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Informe o token JWT."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

var connectionString = builder.Configuration.GetConnectionString("LeituraDb")
    ?? throw new InvalidOperationException("A connection string 'LeituraDb' não foi encontrada.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

var secretKey = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException("A chave secreta do JWT não foi configurada.");

if (Encoding.UTF8.GetByteCount(secretKey) < 32)
    throw new InvalidOperationException("A chave secreta do JWT deve possuir pelo menos 32 bytes.");

var issuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("O emissor do JWT não foi configurado.");

var audience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("O público do JWT não foi configurado.");

builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = issuer,
        ValidAudience = audience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey)
        ),

        ClockSkew = TimeSpan.Zero
    };
});

// Cadastro & Login
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddAuthorization(options => {
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});


// Livros
builder.Services.AddScoped<ILivroRepository, LivroRepository>();
builder.Services.AddScoped<ILivroService, LivroService>();

// Metas
builder.Services.AddScoped<IMetaAnualRepository, MetaAnualRepository>();
builder.Services.AddScoped<IMetaAnualService, MetaAnualService>();

// Estante
builder.Services.AddScoped<IEstanteRepository, EstanteRepository>();
builder.Services.AddScoped<IEstanteService, EstanteService>();

// Progresso
builder.Services.AddScoped<IProgressoService, ProgressoService>();
builder.Services.AddScoped<IProgressoRepository, ProgressoRepository>();

// Lista de desejos
builder.Services.AddScoped<ICategoriaDesejoRepository, CategoriaDesejoRepository>();
builder.Services.AddScoped<IDesejoLeituraRepository, DesejoLeituraRepository>();

builder.Services.AddScoped<ICategoriaDesejoService, CategoriaDesejoService>();
builder.Services.AddScoped<IDesejoLeituraService, DesejoLeituraService>();

// Avaliações
builder.Services.AddScoped<IAvaliacaoRepository, AvaliacaoRepository>();
builder.Services.AddScoped<IAvaliacaoService, AvaliacaoService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
