using MassTransit;

using Vibify.Common.Events.Features.Events.Abstractions;

namespace Vibify.Common.Infrastructure.Features.Events.Abstractions;

public interface IEventHandler<in TEvent> : IConsumer<TEvent>
	where TEvent : class, IEventRequest;
