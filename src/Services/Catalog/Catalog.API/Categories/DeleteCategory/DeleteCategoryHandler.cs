using BuildingBlocks.CQRS;
using BuildingBlocks.Exceptions;
using Catalog.API.Models;
using Marten;

namespace Catalog.API.Categories.DeleteCategory;

public record DeleteCategoryCommand(Guid Id) : ICommand<DeleteCategoryResult>;

public record DeleteCategoryResult(bool IsSuccess);

public class DeleteCategoryCommandHandler(IDocumentSession session)
    : ICommandHandler<DeleteCategoryCommand, DeleteCategoryResult>
{
    public async Task<DeleteCategoryResult> Handle(DeleteCategoryCommand command, CancellationToken cancellationToken)
    {
        var inUse = await session.Query<Product>()
            .AnyAsync(p => p.CategoryIds.Contains(command.Id), cancellationToken);

        if (inUse)
        {
            throw new BadRequestException("Cannot delete a category that is still assigned to one or more products.");
        }

        session.Delete<Category>(command.Id);
        await session.SaveChangesAsync(cancellationToken);

        return new DeleteCategoryResult(true);
    }
}
