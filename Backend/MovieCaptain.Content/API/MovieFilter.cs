namespace MovieCaptain.Content.API;

public class MovieFilter
{
	public string? Title { get; set; }
	public List<Guid>? TagIds { get; set; }
	public List<Guid>? GenreIds { get; set; }
	public bool? IsUkrainian { get; set; }
	public DateOnly? ReleasedAfter { get; set; }
	public DateOnly? ReleasedBefore { get; set; }
	public int? PageSize { get; set; }
	public int? PageNumber { get; set; }
	public string? SortBy { get; set; }
	public string? SortOrder { get; set; }
}