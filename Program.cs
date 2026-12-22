using Exo.WebApi.Contexts;
using Exo.WebApi.Repositories;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ExoContext, ExoContext>();
builder.Services.AddControllers();

// forma de autenticação
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "JwtBearer";
    options.DefaultChallengeScheme = "JwtBearer";
})
// parâmetros de validação do token
.AddJwtBearer("JwtBearer", options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // valida quem esta solicitando.
        ValidateIssuer = true,

        // valida quem esta recebando.
        ValidateAudience = true,

        // define se o tempo de expiracao sera validado.
        ValidateLifetime = true,

        // criptografa a validacao da chave de autenticaçao.
        IssuerSigningKey = new

    SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes("exoapi-chave-autenticacao-segura-com-mais-de-32-chars")),

        // valida o tempo de expiracao do token.
        ClockSkew = TimeSpan.FromMinutes(30),

        // nome do issuer, da origem.
        ValidIssuer = "exoapi.webapi",

        // nome do audiente, para o destino.
        ValidAudience = "exoapi.webapi"

    };
});

builder.Services.AddTransient<ProjetoRepository, ProjetoRepository>();
builder.Services.AddTransient<UsuarioRepository, UsuarioRepository>();

var app = builder.Build();

app.UseRouting();

// habilitar autenticacao
app.UseAuthentication();

// habilitar autorizacao
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();