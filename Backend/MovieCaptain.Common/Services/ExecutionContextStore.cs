namespace MovieCaptain.Common.Services;

public class ExecutionContextStore
{
	private ExecutionContext? _context;

	public void Save(ExecutionContext context)
	{
		_context = context;
	}

	public virtual ExecutionContext? Get() => _context;
}