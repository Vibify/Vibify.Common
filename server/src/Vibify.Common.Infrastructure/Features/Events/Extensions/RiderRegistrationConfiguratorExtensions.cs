using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Common.Infrastructure.Features.Events.Utilities;

using MassTransit;

namespace Vibify.Common.Infrastructure.Features.Events.Extensions;

public static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapEventProducer<TEvent>(Func<TEvent, string> keySelector)
			where TEvent : class, IEventRequest
		{
			riderConfigurator.AddProducer<string, TEvent>(EventUtilities.GetName<TEvent>(), context => keySelector(context.Message));
			riderConfigurator.AddSingleton(keySelector);

			return riderConfigurator;
		}
	}
}
