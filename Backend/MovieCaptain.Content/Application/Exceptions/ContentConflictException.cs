namespace MovieCaptain.Content.Application.Exceptions;

public class ContentConflictException(string contentType, string contentName)
	: Exception($"Content {contentType} {contentName} already exists");