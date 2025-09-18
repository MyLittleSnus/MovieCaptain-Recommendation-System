namespace MovieCaptain.Content.Application.Exceptions;

public class CommentNotFoundException(Guid commentId) : Exception("Comment not found");