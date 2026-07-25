using BuildingBlocks.Messaging.Events;
using Elastic.Clients.Elasticsearch;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Search.API.Consumers;

public class ProductDeletedEventConsumer(ElasticsearchClient client, ILogger<ProductDeletedEventConsumer> logger)
    : IConsumer<ProductDeletedEvent>
{
    public async Task Consume(ConsumeContext<ProductDeletedEvent> context)
    {
        var response = await client.DeleteAsync<Search.API.Models.ProductDocument>(context.Message.ProductId.ToString(), d => d.Index("products"));

        if (!response.IsValidResponse)
        {
            logger.LogError("Failed to remove product {ProductId} from Search: {DebugInfo}", context.Message.ProductId, response.DebugInformation);
            return;
        }

        logger.LogInformation("Removed product {ProductId} from Search", context.Message.ProductId);
    }
}
