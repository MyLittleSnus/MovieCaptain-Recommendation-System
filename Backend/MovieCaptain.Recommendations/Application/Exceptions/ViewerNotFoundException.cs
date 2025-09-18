namespace MovieCaptain.Recommendations.Application.Exceptions;

public class ViewerNotFoundException(Guid id) : Exception($"Viewer with id {id} not found");