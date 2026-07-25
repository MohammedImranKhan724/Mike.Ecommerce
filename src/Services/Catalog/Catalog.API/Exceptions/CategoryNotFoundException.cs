using BuildingBlocks.Exceptions;

namespace Catalog.API.Exceptions;

public class CategoryNotFoundException(Guid id) : NotFoundException("Category", id);
