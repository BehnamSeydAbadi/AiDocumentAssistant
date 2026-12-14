using AiDocumentProcessing.Api;
using AiDocumentProcessing.Api.Endpoints;
using AiDocumentProcessing.Application;
using AiDocumentProcessing.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwagger();

builder.Services.SetUpApplication(builder.Configuration);
builder.Services.SetUpInfrastructure(builder.Configuration);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

AiEndpoints.Map(app);

app.UseConfiguredSwagger();

app.Run();