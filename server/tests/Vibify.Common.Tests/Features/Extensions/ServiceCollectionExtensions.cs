using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Common.Infrastructure.Features.Events.Models;
using Vibify.Common.Tests.Features.Helpers;

using MassTransit;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Vibify.Common.Tests.Features.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddTestEventClient(
			Action<IRiderRegistrationContext, IKafkaFactoryConfigurator>? mapEventHandlers,
			params Assembly[] assemblies)
		{
			serviceCollection.AddSingleton<ITestHarnessFactory>(sp =>
				new TestHarnessFactory(assemblies, sp.GetRequiredService<KafkaOptions>(), sp.GetRequiredService<IConfiguration>(), mapEventHandlers));
			serviceCollection.AddSingleton<IEventClient, EventClient>();
			serviceCollection.AddScoped<IEventPublisher, TestEventPublisher>();

			return serviceCollection;
		}

		public IServiceCollection AddMockImageHandler()
		{
			serviceCollection.AddSingleton(_ => MockFactory.CreateImageHandler());

			return serviceCollection;
		}

		public IServiceCollection AddMockEmailSender()
		{
			serviceCollection.AddScoped(_ => MockFactory.CreateEmailSender());

			return serviceCollection;
		}

		internal IServiceCollection AddMassTransitTestEventClient(
			KafkaOptions options,
			Action<IRiderRegistrationContext, IKafkaFactoryConfigurator>? mapEventHandlers,
			params Assembly[] assemblies)
		{
			serviceCollection.AddMassTransitTestHarness(busConfigurator =>
				busConfigurator.AddKafka(options, null, mapEventHandlers, assemblies));

			return serviceCollection;
		}
	}
}
