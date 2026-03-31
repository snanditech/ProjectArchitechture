using ProjectArchitectureSetup.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureApiLogging();
builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();
await app.InitializeApiAsync();
app.UseApiPipeline();

app.Run();
