namespace MovieCaptain.Identity.Application.Exceptions;

public class IdentityNotFoundException(string identifier)
	: Exception($"Identity with identifier: {identifier} was not found");