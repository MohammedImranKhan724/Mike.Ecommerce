using BuildingBlocks.Messaging.Events;
using Elastic.Clients.Elasticsearch;
using MassTransit;
using Microsoft.Extensions.Logging;
using Search.API.Models;

namespace Search.API.Consumers;

public class ProductCreatedEventConsumer(ElasticsearchClient client, ILogger<ProductCreatedEventConsumer> logger)
    : IConsumer<ProductCreatedEvent>
{
    public async Task Consume(ConsumeContext<ProductCreatedEvent> context)
    {
        var message = context.Message;

        var document = new ProductDocument
        {
            ProductId = message.ProductId,
            Name = message.Name,
            Description = message.Description,
            Price = message.Price,
            Category = message.Category,
            ImageFile = message.ImageFile,
            Brand = message.Brand,
            ImageUrls = message.ImageUrls
        };

        // Upsert, not insert — idempotent by ProductId, so a redelivered event just re-writes the
        // same document instead of erroring or duplicating (Search never needs an outbox/inbox).
        var response = await client.IndexAsync(document, request => request
            .Index("products")
            .Id(message.ProductId.ToString()));

        // This client does NOT throw on a failed write by default — it returns a response with
        // IsValidResponse=false, which silently no-ops if you don't check it.
        if (!response.IsValidResponse)
        {
            logger.LogError("Failed to index product {ProductId} in Search: {DebugInfo}", message.ProductId, response.DebugInformation);
            return;
        }

        logger.LogInformation("Indexed product {ProductId} in Search", message.ProductId);
    }
}
