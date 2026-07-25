namespace Basket.API.Dtos;

// Structurally matches BuildingBlocks.Messaging.Events.BasketCheckoutedEvent (minus Items,
// UserName, TotalPrice, which the handler fills in from the loaded cart) so Mapster's
// .Adapt<>() can map it field-for-field with zero configuration.
public record BasketCheckoutDto(
    Guid CustomerId,
    string FirstName,
    string LastName,
    string EmailAddress,
    string AddressLine,
    string Country,
    string State,
    string ZipCode,
    string CardName,
    string CardNumber,
    string Expiration,
    string Cvv,
    int PaymentMethod,
    string? PromoCode = null);
