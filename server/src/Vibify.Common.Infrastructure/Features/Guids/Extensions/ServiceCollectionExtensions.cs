using Vibify.Common.Domain.Features.Guids.Abstractions;
using Vibify.Common.Infrastructure.Features.Guids.Helpers;

namespace Vibify.Common.Infrastructure.Features.Guids.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddGuids()
		{
			serviceCollection.AddScoped<IGuidProvider, GuidProvider>();

			return serviceCollection;
		}
	}
}
