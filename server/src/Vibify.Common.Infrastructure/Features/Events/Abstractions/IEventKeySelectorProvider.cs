using Vibify.Common.Events.Features.Events.Abstractions;

namespace Vibify.Common.Infrastructure.Features.Events.Abstractions;

public interface IEventKeySelectorProvider
{
	public Func<TEvent, string> GetKeySelector<TEvent>()
		where TEvent : class, IEventRequest;
}
