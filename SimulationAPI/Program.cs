using System.Text.Json.Serialization;
using WebApplication1;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
        // You might also want to set MaxDepth if your object graph is intentionally deep
        // options.JsonSerializerOptions.MaxDepth = 256; // Example: increase max depth
    });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Create a single instance of NamedPipeServerService and register it as a singleton.
// This instance will be shared between the hosted service and other services that inject it.
builder.Services.AddSingleton<NamedPipeServerService>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<NamedPipeServerService>>();
    return new NamedPipeServerService(logger);
});

// Register the *already created* singleton instance as a hosted service.
// This tells the host to manage the lifecycle (StartAsync, StopAsync) of the *same* instance.
builder.Services.AddHostedService(sp => sp.GetRequiredService<NamedPipeServerService>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();