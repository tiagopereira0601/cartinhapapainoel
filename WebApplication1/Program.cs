using PapaiNoel.Data;
using PapaiNoel.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ICartinhaRepository, CartinhaRepository>();
builder.Services.AddScoped<ICartinhaService, CartinhaService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
