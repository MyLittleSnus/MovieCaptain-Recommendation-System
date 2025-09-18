namespace MovieCaptain.Content.Application.Reviews.Commentary.Exceptions;

public class ReviewCommentaryNotFoundException(Guid commentId): Exception($"Comment {commentId} not found");