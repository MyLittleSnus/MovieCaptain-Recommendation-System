using MediatR;
using Microsoft.EntityFrameworkCore;

using MovieCaptain.Content.Application.Reviews.Queries;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content.Application.Reviews.Handlers;

public class GetFilteredReviewsQueryHandler : IRequestHandler<GetFilteredReviewsQuery, IEnumerable<Review>>
{
	private readonly ContentDbContext _context;

	public GetFilteredReviewsQueryHandler(ContentDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<Review>> Handle(GetFilteredReviewsQuery request, CancellationToken cancellationToken)
	{
		IQueryable<Review> query = _context.Reviews
			.Include(r => r.Author)
			.Include(r => r.Movie)
			.Include(r => r.Reactions)
			.AsQueryable();

		if (!string.IsNullOrWhiteSpace(request.Filter.Title))
		{
			query = query.Where(r => r.Title.ToLower().Contains(request.Filter.Title.ToLower()));
		}

		if (request.Filter.MovieId is not null)
		{
			query = query.Where(r => r.MovieId == request.Filter.MovieId);
		}

		if (request.Filter.Rating is not null)
		{
			query = query.Where(r => r.Rating >= request.Filter.Rating);
		}

		return await query.ToListAsync(cancellationToken);
	}
}