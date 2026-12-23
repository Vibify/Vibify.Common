using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

using Vibify.Common.Domain.Features.AccessTokens.Utilities;
using Vibify.Common.Domain.Features.Common.Extensions;
using Vibify.Common.Presentation.Features.Authorizations.Extensions;
using Vibify.Common.Presentation.Features.Authorizations.Helpers;
using Vibify.Common.Presentation.Features.Controllers.Abstractions;
using Vibify.Common.Presentation.Features.Controllers.Helpers;
using Vibify.Common.Presentation.Features.Controllers.Helpers.FromClaim;
using Vibify.Common.Presentation.Features.Controllers.Helpers.FromCookie;
using Vibify.Common.Presentation.Features.Controllers.Models;
using Vibify.Common.Presentation.Features.Controllers.Utilities;

namespace Vibify.Common.Presentation.Features.Controllers.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddAuthorizationPolicies()
		{
			serviceCollection.AddAuthorizationHandler<RolesAuthorizationHandler>();

			serviceCollection.AddAuthorizationBuilder()
				.SetDefaultPolicy(new AuthorizationPolicyBuilder()
					.RequireAuthenticatedUser()
					.RequireClaim(DefaultClaims.Id)
					.Build());

			return serviceCollection;
		}

		public IServiceCollection AddApiControllers()
		{
			serviceCollection.AddHttpContextAccessor()
							 .AddScoped<ICookieStore, CookieStore>();

			serviceCollection.AddControllers(options =>
			{
				options.ValueProviderFactories.Add(new FromClaimValueProviderFactory());
				options.ValueProviderFactories.Add(new FromCookieValueProviderFactory());
				options.Conventions.Add(new CamelCaseQueryConvention());
				options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
			})
			.AddJsonOptions(options =>
			{
				options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
				options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
			})
			.AddControllersAsServices();

			serviceCollection.Configure<ApiBehaviorOptions>(options => options.SuppressInferBindingSourcesForParameters = true);

			serviceCollection.AddApiVersioning(options => options.ReportApiVersions = true)
							 .AddMvc();

			return serviceCollection;
		}

		public IServiceCollection AddCorsPolicies(IConfiguration configuration)
		{
			serviceCollection.AddValidatedOptions<CorsOptions>(CorsOptions.SectionName);
			var options = configuration.GetOptions<CorsOptions>(CorsOptions.SectionName);

			serviceCollection.AddCors(o =>
			{
				o.AddPolicy(CorsPolicies.SpecificOrigins, builder =>
					builder.WithOrigins(options.AllowedOrigins.Split(", "))
						   .AllowAnyHeader()
						   .AllowAnyMethod());
			});

			return serviceCollection;
		}

		public IServiceCollection AddRateLimiterPolicies(IConfiguration configuration)
		{
			serviceCollection.AddValidatedOptions<RateLimiterPolicyOptions>(RateLimiterPolicyOptions.SectionName);
			var rateLimiterOptions = configuration.GetOptions<RateLimiterPolicyOptions>(RateLimiterPolicyOptions.SectionName);

			serviceCollection.Configure<ForwardedHeadersOptions>(options =>
			{
				options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
				options.KnownIPNetworks.Clear();
				options.KnownProxies.Clear();
			});

			serviceCollection.AddRateLimiter(options =>
			{
				options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

				options.AddPolicy(RateLimiterPolicies.Default,
					httpContext => RateLimitPartition.GetSlidingWindowLimiter(
						partitionKey: httpContext.User.FindFirstValue(DefaultClaims.Id) ?? httpContext.Connection.RemoteIpAddress?.ToString(),
						factory: _ => new SlidingWindowRateLimiterOptions
						{
							PermitLimit = rateLimiterOptions.PermitLimit,
							Window = rateLimiterOptions.Window,
							SegmentsPerWindow = rateLimiterOptions.SegmentsPerWindow,
						}));
			});

			return serviceCollection;
		}
	}
}
