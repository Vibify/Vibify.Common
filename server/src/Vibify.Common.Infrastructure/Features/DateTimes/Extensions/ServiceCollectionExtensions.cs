using Vibify.Common.Domain.Features.DateTimes.Abstractions;
using Vibify.Common.Infrastructure.Features.DateTimes.Helpers;

namespace Vibify.Common.Infrastructure.Features.DateTimes.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddDateTimes()
		{
			serviceCollection.AddSingleton<IDateTimeProvider, DateTimeProvider>();

			return serviceCollection;
		}
	}
}
