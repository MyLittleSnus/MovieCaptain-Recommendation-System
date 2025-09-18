namespace MovieCaptain.Common.Models;

public abstract class ModuleExchangeMessage
{
	public Guid MessageId { get; init; } = Guid.NewGuid();
	public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}