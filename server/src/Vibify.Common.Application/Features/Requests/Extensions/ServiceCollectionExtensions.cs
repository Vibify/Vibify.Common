using System.Reflection;

using Vibify.Common.Application.Features.Databases.PipelineBehaviors;
using Vibify.Common.Application.Features.Requests.Abstractions;
using Vibify.Common.Application.Features.Requests.Helpers;
using Vibify.Common.Application.Features.Validations.PipelineBehaviors;

namespace Vibify.Common.Application.Features.Requests.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddRequests(params Assembly[] assemblies)
		{
			serviceCollection.AddMediatR(
				cf =>
				{
					cf.RegisterServicesFromAssemblies(assemblies);

					cf.AddOpenBehavior(typeof(ValidationPipelineBehavior<,>));
					cf.AddOpenBehavior(typeof(UnitOfWorkPipelineBehavior<,>));
				});

			serviceCollection.AddScoped<IApplicationSender, ApplicationSender>();

			return serviceCollection;
		}
	}
}
