namespace MovieCaptain.Content.Application.Movies.Exceptions;

public class MovieNotFoundException(Guid movieId) : Exception($"Movie with id {movieId} was not found");