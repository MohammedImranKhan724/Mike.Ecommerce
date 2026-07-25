using System.Reflection;
using BuildingBlocks.Messaging.MassTransit;
using BuildingBlocks.Observability;
using Carter;
using Elastic.Clients.Elasticsearch;

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("search-api");

builder.Services.AddCarter();

builder.Services.AddSingleton(new ElasticsearchClient(
    new ElasticsearchClientSettings(new Uri(builder.Configuration["Elasticsearch:Url"] ?? "http://localhost:9200"))
        .DefaultIndex("products")));

// Consumer-only (indexes what Catalog publishes) — never publishes itself, so no outbox needed.
builder.Services.AddMessageBroker(builder.Configuration, assembly: Assembly.GetExecutingAssembly());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapCarter();

app.UseObservability();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
