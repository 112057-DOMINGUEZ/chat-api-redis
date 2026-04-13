using BDII_TP.Hubs;
using BDII_TP.Repositories;
using BDII_TP.Services.Implementations;
using BDII_TP.Services.Interfaces;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var redisSection = sp.GetRequiredService<IConfiguration>().GetSection("Redis");
    var host = redisSection["Host"] ?? "localhost";
    var port = int.TryParse(redisSection["Port"], out var p) ? p : 6379;
    var password = redisSection["Password"];
    var user = redisSection["User"] ?? "default";
    var ssl = redisSection.GetValue<bool>("Ssl");
    var abortOnFail = redisSection.GetValue<bool?>("AbortOnConnectFail") ?? false;

    var config = new ConfigurationOptions
    {
        EndPoints = { { host, port } },
        User = user,
        AbortOnConnectFail = abortOnFail
    };
    if (!string.IsNullOrEmpty(password))
        config.Password = password;
    if (ssl)
        config.Ssl = true;

    return ConnectionMultiplexer.Connect(config);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddSignalR();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapHub<ChatHub>("/chatHub");
app.Run();
