using IoT.Application.Interfaces;
using IoT.Application.Services;
using IoT.Domain.Interfaces;
using IoT.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// --- Configuração de Injeção de Dependência (DI) ---

// 1. Registrar o Serviço de Aplicação (Scoped: criado a cada requisição HTTP)
builder.Services.AddScoped<ITelemetryService, TelemetryService>();

// 2. Registrar os Repositórios (Infraestrutura)
// Aqui você diz qual implementação de banco usar para cada interface
builder.Services.AddScoped<ISqlRepository, SqlTelemetryRepository>();
builder.Services.AddScoped<ICassandraRepository, CassandraTelemetryRepository>();

// 3. Registrar o Contexto do Banco de Dados (EF Core)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --------------------------------------------------

builder.Services.AddControllers();
// ... restante das configurações (Swagger, etc.)
// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
