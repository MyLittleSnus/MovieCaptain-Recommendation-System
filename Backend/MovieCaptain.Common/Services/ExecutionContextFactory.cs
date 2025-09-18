using System.Security.Claims;

namespace MovieCaptain.Common.Services;

public class ExecutionContextFactory
{
	private readonly ExecutionContextStore _store;

	public ExecutionContextFactory(ExecutionContextStore store)
	{
		_store = store;
	}

	public ExecutionContext Create(Guid id, ClaimsPrincipal user)
	{
		ExecutionContext context =  new(id, user);
		_store.Save(context);

		return context;
	}
}