using Vibify.Common.Domain.Features.DateTimes.Abstractions;
using Vibify.Common.Domain.Features.Guids.Abstractions;
using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Common.Tests.Features.Utilities;

namespace Vibify.Common.Domain.Tests.Features.Utilities;

public static class DomainMockFactory
{
	public static IEventPublisher CreateEventPublisher()
	{
		return Mocker.Mock<IEventPublisher>();
	}

	public static IGuidProvider CreateGuidProvider()
	{
		return Mocker.Mock<IGuidProvider>();
	}

	public static IDateTimeProvider CreateDateTimeProvider()
	{
		return Mocker.Mock<IDateTimeProvider>();
	}
}
