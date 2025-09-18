using MediatR;
using Microsoft.EntityFrameworkCore;
using MovieCaptain.Content.Application.Reviews.Queries;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content.Application.Reviews.Handlers;

public class GetReviewQueryHandler : IRequestHandler<GetReviewByIdQuery, Review?>
{
	private readonly ContentDbContext _context;

	public GetReviewQueryHandler(ContentDbContext context)
	{
		_context = context;
	}

	public async Task<Review?> Handle(GetReviewByIdQuery request, CancellationToken cancellationToken)
	{
		Review? found = await _context.Reviews
			.Include(r => r.Movie)
			.Include(r => r.Author)
			.Include(r => r.Reactions)
			.ThenInclude(reaction => reaction.Author)
			.Include(r => r.Commentaries)
			.ThenInclude(c => c.Author)
			.Include(r => r.Commentaries)
			.ThenInclude(c => c.Reactions)
			.ThenInclude(r => r.Author)
			.FirstOrDefaultAsync(r => r.Id == request.ReviewId, cancellationToken);

		return found;
	}
}