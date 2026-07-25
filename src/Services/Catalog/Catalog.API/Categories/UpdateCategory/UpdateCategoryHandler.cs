using BuildingBlocks.CQRS;
using Catalog.API.Exceptions;
using Catalog.API.Models;
using FluentValidation;
using Marten;

namespace Catalog.API.Categories.UpdateCategory;

public record UpdateCategoryCommand(Guid Id, string Name, string Slug, string? Description) : ICommand<UpdateCategoryResult>;

public record UpdateCategoryResult(bool IsSuccess);

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(100);
    }
}

public class UpdateCategoryCommandHandler(IDocumentSession session)
    : ICommandHandler<UpdateCategoryCommand, UpdateCategoryResult>
{
    public async Task<UpdateCategoryResult> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await session.LoadAsync<Category>(command.Id, cancellationToken)
            ?? throw new CategoryNotFoundException(command.Id);

        category.Name = command.Name;
        category.Slug = command.Slug;
        category.Description = command.Description;

        session.Update(category);
        await session.SaveChangesAsync(cancellationToken);

        return new UpdateCategoryResult(true);
    }
}
