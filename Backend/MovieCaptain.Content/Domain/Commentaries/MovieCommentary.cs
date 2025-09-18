namespace MovieCaptain.Content.Domain.Commentaries;

public class MovieCommentary : Commentary
{
	public Guid MovieId { get; init; }
	public Movie Movie { get; init; }
	public string Title { get; init; } = string.Empty;

	public int Stars
	{
		get => _stars;
		set
		{
			_stars = value switch
			{
				<= 0 => 1,
				> 5 => 5,
				_ => value
			};
		}
	}

	private int _stars = 1;
}