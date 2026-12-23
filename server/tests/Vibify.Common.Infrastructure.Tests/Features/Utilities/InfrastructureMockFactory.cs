using MassTransit;

using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Common.Tests.Features.Utilities;

namespace Vibify.Common.Infrastructure.Tests.Features.Utilities;

public static class InfrastructureMockFactory
{
	public static ConsumeContext<TEvent> CreateConsumerContext<TEvent>(TEvent message, CancellationToken cancellationToken)
		where TEvent : class, IEventRequest
	{
		var consumeContext = Mocker.Mock<ConsumeContext<TEvent>>();

		consumeContext.Message.ReturnsResponse(message);
		consumeContext.CancellationToken.ReturnsResponse(cancellationToken);

		return consumeContext;
	}
}
