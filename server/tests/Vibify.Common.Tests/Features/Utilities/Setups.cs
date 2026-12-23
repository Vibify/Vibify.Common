using Microsoft.Extensions.DependencyInjection;

using Vibify.Common.Application.Features.Requests.Abstractions;
using Vibify.Common.Domain.Features.Images.Abstractions;
using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;

namespace Vibify.Common.Tests.Features.Utilities;

public static class Setups
{
	extension(IServiceProvider serviceProvider)
	{
		public IEventClient GetEventClient()
		{
			return serviceProvider.GetRequiredService<IEventClient>();
		}

		public IImageHandler GetImageHandler()
		{
			return serviceProvider.GetRequiredService<IImageHandler>();
		}

		public IApplicationSender GetSender()
		{
			return serviceProvider.GetRequiredService<IApplicationSender>();
		}

		public IBaseAccessTokenGenerator GetBaseAccessTokenGenerator()
		{
			return serviceProvider.GetRequiredService<IBaseAccessTokenGenerator>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public IEventClient GetEventClient()
		{
			return serviceScope.ServiceProvider.GetEventClient();
		}

		public IImageHandler GetImageHandler()
		{
			return serviceScope.ServiceProvider.GetImageHandler();
		}

		public IApplicationSender GetSender()
		{
			return serviceScope.ServiceProvider.GetSender();
		}

		public IBaseAccessTokenGenerator GetBaseAccessTokenGenerator()
		{
			return serviceScope.ServiceProvider.GetBaseAccessTokenGenerator();
		}
	}
}
