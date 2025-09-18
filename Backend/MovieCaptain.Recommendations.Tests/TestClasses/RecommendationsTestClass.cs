using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Algorithms;
using Xunit;

namespace MovieCaptain.Recommendations.Tests.TestClasses;

[Collection(nameof(RecommendationsTestClass))]
public class RecommendationsTestClass
{
	[Fact]
	public void GetRelevant_ShouldReturnEmpty_WhenLibraryIsEmpty()
	{
		CosineRecommendationSystem system = new ();
		Viewer viewer = new Viewer(Guid.NewGuid(), "test user", "test username") { Preferences = new List<Movie>() };

		Dictionary<Guid, MovieRecommendationMetadata> result = system.GetRelevant(viewer, new List<Movie>());

		Assert.Empty(result);
	}

	[Fact]
	public void GetRelevant_ShouldExcludeSeenMovies()
	{
		Movie seenMovie = new(
			Guid.NewGuid(),
			"test movie 1",
			"test movie 2",
			DateOnly.FromDateTime(DateTime.Now),
			true,
			"Ukraine",
			[1.0, 0.0, 1.0]);
		Movie unseenMovie = new(
			Guid.NewGuid(),
			"test movie 2",
			"test movie 2",
			DateOnly.FromDateTime(DateTime.Now.AddDays(-1)),
			false,
			"USA",
			[0.0, 1.0, 1.0]);

		Viewer viewer = new Viewer(Guid.NewGuid(), "Test user", "test surname") { Preferences = new List<Movie> { seenMovie } };
		var library = new List<Movie> { seenMovie, unseenMovie };

		var system = new CosineRecommendationSystem();
		var result = system.GetRelevant(viewer, library);

		Assert.Single(result);
		Assert.True(result.ContainsKey(unseenMovie.Id));
		Assert.False(result.ContainsKey(seenMovie.Id));
	}

	[Fact]
	public void GetRelevant_ShouldCalculateCosineScoresAndFilterBelowAverage()
	{
		Movie prefMovie = new(
			Guid.NewGuid(),
			"test movie 1",
			"test movie 1",
			DateOnly.FromDateTime(DateTime.Now.AddDays(-1)),
			false,
			"USA",
			[1.0, 1.0, 0.0]);
		Movie m1 = new(
			Guid.NewGuid(),
			"test movie 2",
			"test movie 2",
			DateOnly.FromDateTime(DateTime.Now.AddDays(-1)),
			false,
			"USA",
			[1.0, 0.0, 1.0 ]);
		Movie m2 = new(
			Guid.NewGuid(),
			"test movie 3",
			"test movie 3",
			DateOnly.FromDateTime(DateTime.Now.AddDays(-1)),
			true,
			"Ukraine",
			[1.0, 1.0, 0.0]);

		var viewer = new Viewer(Guid.NewGuid(), "test user", "test surname") { Preferences = new List<Movie> { prefMovie } };
		var library = new List<Movie> { prefMovie, m1, m2 };

		var system = new CosineRecommendationSystem();
		var result = system.GetRelevant(viewer, library);

		Assert.Contains(m2.Id, result.Keys);
		Assert.DoesNotContain(prefMovie.Id, result.Keys);
	}
}