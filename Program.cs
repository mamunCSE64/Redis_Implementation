using Microsoft.EntityFrameworkCore;
using Project2.Context;
using Project2.Repo;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB
//Write
builder.Services.AddDbContext<ApplicationWriteDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("WriteDb")));
//Read
builder.Services.AddDbContext<ApplicationReadDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("ReadDb")));
// Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(
        builder.Configuration["Redis:ConnectionString"]
    ));

builder.Services.AddScoped<IRedisService, RedisService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();