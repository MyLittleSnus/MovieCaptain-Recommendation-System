namespace MovieCaptain.Recommendations.Application.Exceptions;

public class MovieNotFoundException(Guid movieId) : Exception($"Movie with id {movieId} not found");