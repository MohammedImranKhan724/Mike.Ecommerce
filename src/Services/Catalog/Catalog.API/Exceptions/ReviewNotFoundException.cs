using BuildingBlocks.Exceptions;

namespace Catalog.API.Exceptions;

public class ReviewNotFoundException(Guid id) : NotFoundException("Review", id);
