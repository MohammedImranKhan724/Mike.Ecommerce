using BuildingBlocks.Messaging.Events;
using Elastic.Clients.Elasticsearch;
using MassTransit;
using Microsoft.Extensions.Logging;
using Search.API.Models;

namespace Search.API.Consumers;

public class ProductUpdatedEventConsumer(ElasticsearchClient client, ILogger<ProductUpdatedEventConsumer> logger)
    : IConsumer<ProductUpdatedEvent>
{
    public async Task Consume(ConsumeContext<ProductUpdatedEvent> context)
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

        var response = await client.IndexAsync(document, request => request
            .Index("products")
            .Id(message.ProductId.ToString()));

        if (!response.IsValidResponse)
        {
            logger.LogError("Failed to re-index product {ProductId} in Search: {DebugInfo}", message.ProductId, response.DebugInformation);
            return;
        }

        logger.LogInformation("Re-indexed product {ProductId} in Search", message.ProductId);
    }
}
