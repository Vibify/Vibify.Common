using Microsoft.AspNetCore.Authorization;

namespace Vibify.Common.Presentation.Features.Authorizations.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddAuthorizationHandler<TAuthorizationHandler>()
			where TAuthorizationHandler : class, IAuthorizationHandler
		{
			serviceCollection.AddScoped<IAuthorizationHandler, TAuthorizationHandler>();

			return serviceCollection;
		}
	}
}
