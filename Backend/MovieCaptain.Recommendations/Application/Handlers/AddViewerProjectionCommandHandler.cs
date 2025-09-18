using MediatR;

using Microsoft.Extensions.Logging;

using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class AddViewerProjectionCommandHandler : IRequestHandler<CreateViewerProjectionCommand>
{
	private readonly RecommendationsDbContext _context;
	private readonly ILogger<AddViewerProjectionCommandHandler> _logger;

	public AddViewerProjectionCommandHandler(ILogger<AddViewerProjectionCommandHandler> logger, RecommendationsDbContext context)
	{
		_logger = logger;
		_context = context;
	}

	public async Task Handle(CreateViewerProjectionCommand request, CancellationToken cancellationToken)
	{
		if (_context.Viewers.Any(v => v.Id == request.Identity.Id))
			throw new InvalidOperationException($"Viewer {request.Identity.Id} already exists");

		_context.Viewers.Add(new Viewer(request.Identity.Id, request.Identity.Name, request.Identity.LastName));

		await _context.SaveChangesAsync(cancellationToken);

		_logger.LogInformation("Viewer {FullName} projection has been registered", request.Identity.TotalName);
	}
}