namespace MovieCaptain.Content.Application.Reviews.Exceptions;

public class ReviewNotFoundException(Guid reviewId)	: Exception($"Review {reviewId} was not found");