namespace Ordering.Domain.ValueObjects;

public record Payment
{
    public string CardName { get; }
    public string CardNumber { get; }
    public string Expiration { get; }
    public string Cvv { get; }
    public int PaymentMethod { get; }

    private Payment(string cardName, string cardNumber, string expiration, string cvv, int paymentMethod)
    {
        CardName = cardName;
        CardNumber = cardNumber;
        Expiration = expiration;
        Cvv = cvv;
        PaymentMethod = paymentMethod;
    }

    public static Payment Of(string cardName, string cardNumber, string expiration, string cvv, int paymentMethod)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cardName);
        ArgumentException.ThrowIfNullOrWhiteSpace(cardNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(expiration);
        ArgumentException.ThrowIfNullOrWhiteSpace(cvv);

        return new Payment(cardName, cardNumber, expiration, cvv, paymentMethod);
    }
}
