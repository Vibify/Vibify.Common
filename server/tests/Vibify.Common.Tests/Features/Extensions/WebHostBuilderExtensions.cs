using Microsoft.AspNetCore.Hosting;

using Vibify.Common.Infrastructure.Features.AccessTokens.Models;
using Vibify.Common.Infrastructure.Features.Caches.Models;
using Vibify.Common.Infrastructure.Features.Databases.Models;
using Vibify.Common.Infrastructure.Features.Emails.Models;
using Vibify.Common.Infrastructure.Features.Events.Models;
using Vibify.Common.Infrastructure.Features.Images.Models;
using Vibify.Common.Infrastructure.Features.Summarizers.Models;
using Vibify.Common.Infrastructure.Features.Telemetries.Models;
using Vibify.Common.Presentation.Features.Common.Models;
using Vibify.Common.Presentation.Features.Controllers.Models;

namespace Vibify.Common.Tests.Features.Extensions;

public static class WebHostBuilderExtensions
{
	extension(IWebHostBuilder webHostBuilder)
	{
		public void UpdateMongoConfiguration(string connectionString)
		{
			webHostBuilder.UseSetting(
				MongoOptions.SectionName.ToSectionKey(nameof(MongoOptions.ConnectionString)),
				connectionString);

			webHostBuilder.UseSetting(MongoOptions.SectionName.ToSectionKey(nameof(MongoOptions.Name)),
				MockValues.MongoName);
		}

		public void UpdateRedisConfiguration(string connectionString)
		{
			webHostBuilder.UseSetting(
				RedisOptions.SectionName.ToSectionKey(nameof(RedisOptions.ConnectionString)),
				connectionString);
		}

		public void UpdateKafkaConfiguration(string connectionString)
		{
			webHostBuilder.UseSetting(
				KafkaOptions.SectionName.ToSectionKey(nameof(KafkaOptions.ConnectionString)),
				connectionString);

			webHostBuilder.UseSetting(
				KafkaOptions.SectionName.ToSectionKey(nameof(KafkaOptions.Username)),
				MockValues.KafkaUsername);

			webHostBuilder.UseSetting(
				KafkaOptions.SectionName.ToSectionKey(nameof(KafkaOptions.Password)),
				MockValues.KafkaPassword);
		}

		public void UpdateCloudinaryConfiguration()
		{
			webHostBuilder.UseSetting(
				CloudinaryOptions.SectionName.ToSectionKey(nameof(CloudinaryOptions.CloudName)),
				MockValues.CloudinaryCloudName);

			webHostBuilder.UseSetting(
				CloudinaryOptions.SectionName.ToSectionKey(nameof(CloudinaryOptions.ApiKey)),
				MockValues.CloudinaryApiKey);

			webHostBuilder.UseSetting(
				CloudinaryOptions.SectionName.ToSectionKey(nameof(CloudinaryOptions.ApiSecret)),
				MockValues.CloudinaryApiSecret);
		}

		public void UpdateAnthropicConfiguration()
		{
			webHostBuilder.UseSetting(
				AnthropicOptions.SectionName.ToSectionKey(nameof(AnthropicOptions.ApiKey)),
				MockValues.AnthropicApiKey);

			webHostBuilder.UseSetting(
				AnthropicOptions.SectionName.ToSectionKey(nameof(AnthropicOptions.Model)),
				MockValues.AnthropicModel);
		}

		public void UpdateSendGridConfiguration()
		{
			webHostBuilder.UseSetting(
				SendGridOptions.SectionName.ToSectionKey(nameof(SendGridOptions.Sender)),
				MockValues.SendGridSender);

			webHostBuilder.UseSetting(
				SendGridOptions.SectionName.ToSectionKey(nameof(SendGridOptions.ApiKey)),
				MockValues.SendGridApiKey);
		}

		public void UpdateAccessTokenConfiguration()
		{
			webHostBuilder.UseSetting(
				AccessTokenOptions.SectionName.ToSectionKey(nameof(AccessTokenOptions.SecurityKey)),
				MockValues.AccessTokenSecurityKey);

			webHostBuilder.UseSetting(
				AccessTokenOptions.SectionName.ToSectionKey(nameof(AccessTokenOptions.Issuer)),
				MockValues.AccessTokenIssuer);

			webHostBuilder.UseSetting(
				AccessTokenOptions.SectionName.ToSectionKey(nameof(AccessTokenOptions.Audience)),
				MockValues.AccessTokenAudience);
		}

		public void UpdateOpenTelemetryConfiguration()
		{
			webHostBuilder.UseSetting(
				OpenTelemetryOptions.SectionName.ToSectionKey(nameof(OpenTelemetryOptions.Endpoint)),
				MockValues.OpenTelemetryEndpoint);
		}

		public void UpdateCorsConfiguration()
		{
			webHostBuilder.UseSetting(
				CorsOptions.SectionName.ToSectionKey(nameof(CorsOptions.AllowedOrigins)),
				MockValues.CorsAllowedOrigins);
		}

		public void UpdateMainConfiguration()
		{
			webHostBuilder.UseSetting(
				MainOptions.SectionName.ToSectionKey(nameof(MainOptions.BaseUrl)),
				MockValues.MainBaseUrl);
		}
	}
}
