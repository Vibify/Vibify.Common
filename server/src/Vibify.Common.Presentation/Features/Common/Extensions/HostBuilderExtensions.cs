using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Vibify.Common.Presentation.Features.Common.Extensions;

public static class HostBuilderExtensions
{
	extension(IHostBuilder hostBuilder)
	{
		public IHostBuilder UseSecrets()
		{
			hostBuilder.ConfigureAppConfiguration(configuration => configuration.AddKeyPerFile("/run/secrets", optional: true));

			return hostBuilder;
		}

		public IHostBuilder UseServiceProviders()
		{
			hostBuilder.UseDefaultServiceProvider(options => options.ValidateOnBuild = false);

			return hostBuilder;
		}
	}
}
