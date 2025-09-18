namespace MovieCaptain.Content.Application.Exceptions;

public class AuthorNotFoundException(Guid authorId)
	: Exception($"Author with id {authorId} was not found");