using System.Reflection;

using MassTransit;

using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Common.Infrastructure.Features.Events.Abstractions;
using Vibify.Common.Infrastructure.Features.Events.Helpers;
using Vibify.Common.Infrastructure.Features.Events.Models;

namespace Vibify.Common.Infrastructure.Features.Events.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddEvents(
			IConfiguration configuration,
			Action<IRiderRegistrationConfigurator>? mapEventProducers,
			Action<IRiderRegistrationContext, IKafkaFactoryConfigurator>? mapEventHandlers,
			params Assembly[] assemblies)
		{
			serviceCollection.AddValidatedOptions<KafkaOptions>(KafkaOptions.SectionName);
			var options = configuration.GetOptions<KafkaOptions>(KafkaOptions.SectionName);

			serviceCollection.AddMassTransit(busConfigurator =>
				busConfigurator.AddKafka(options, mapEventProducers, mapEventHandlers, assemblies));

			serviceCollection
				.AddScoped<IEventKeySelectorProvider, EventKeySelectorProvider>()
				.AddScoped<IEventPublisher, EventPublisher>();

			return serviceCollection;
		}
	}
}
