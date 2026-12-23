using Microsoft.Extensions.DependencyInjection;

using Vibify.Common.Events.Features.Events.Abstractions;

namespace Vibify.Common.Infrastructure.Tests.Features.Utilities;

public static class Setups
{
	extension(IServiceProvider serviceProvider)
	{
		public IEventPublisher GetEventPublisher()
		{
			return serviceProvider.GetRequiredService<IEventPublisher>();
		}

	}

	extension(IServiceScope serviceScope)
	{
		public IEventPublisher GetEventPublisher()
		{
			return serviceScope.ServiceProvider.GetEventPublisher();
		}
	}
}
