namespace Shopping.Web.Models;

public class ReviewModel
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = default!;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public record CreateReviewRequest(int Rating, string? Comment);

public record CreateReviewResponse(Guid Id, double RatingAverage, int RatingCount);
