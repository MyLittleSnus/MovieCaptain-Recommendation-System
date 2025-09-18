namespace MovieCaptain.Common.Services;

public class ExecutionContextAccessor
{
	private readonly ExecutionContextStore _store;

	public ExecutionContextAccessor(ExecutionContextStore store)
	{
		_store = store;
	}

	public virtual ExecutionContext? Get() => _store.Get();
}