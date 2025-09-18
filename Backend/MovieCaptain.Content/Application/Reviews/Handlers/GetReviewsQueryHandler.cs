using MediatR;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Content.Application.Reviews.Queries;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content.Application.Reviews.Handlers;

public class GetReviewsQueryHandler : IRequestHandler<GetReviewsQuery, IEnumerable<Review>>
{
	private readonly ContentDbContext _context;

	public GetReviewsQueryHandler(ContentDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<Review>> Handle(GetReviewsQuery request, CancellationToken cancellationToken)
	{
		List<Review> reviews = await _context.Reviews
			.Include(r => r.Movie)
			.Include(r => r.Author)
			.Include(r => r.Reactions)
			.ThenInclude(reaction => reaction.Author)
			.Include(r => r.Commentaries)
			.ThenInclude(c => c.Author)
			.ToListAsync(cancellationToken: cancellationToken);

		return reviews;
	}
}