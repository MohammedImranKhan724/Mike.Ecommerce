using BuildingBlocks.CQRS;
using BuildingBlocks.Messaging.Events;
using MassTransit;
using Marten;

namespace Catalog.API.Products.DeleteProduct;

public record DeleteProductCommand(Guid Id) : ICommand<DeleteProductResult>;

public record DeleteProductResult(bool IsSuccess);

public class DeleteProductCommandHandler(IDocumentSession session, IPublishEndpoint publishEndpoint)
    : ICommandHandler<DeleteProductCommand, DeleteProductResult>
{
    public async Task<DeleteProductResult> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        session.Delete<Models.Product>(command.Id);
        await session.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(new ProductDeletedEvent { ProductId = command.Id }, cancellationToken);

        return new DeleteProductResult(true);
    }
}
