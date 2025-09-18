using MovieCaptain.Recommendations.Domain;

namespace MovieCaptain.Recommendations.Application.Models;

public record RecommendationOutput(Movie Movie, double SimilarityRate);