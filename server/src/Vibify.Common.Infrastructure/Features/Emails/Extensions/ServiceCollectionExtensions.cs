using SendGrid;

using Vibify.Common.Domain.Features.Emails.Abstractions;
using Vibify.Common.Infrastructure.Features.Emails.Helpers;
using Vibify.Common.Infrastructure.Features.Emails.Models;

namespace Vibify.Common.Infrastructure.Features.Emails.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddEmailSenders(IConfiguration configuration)
		{
			serviceCollection.AddValidatedOptions<SendGridOptions>(SendGridOptions.SectionName);

			var options = configuration.GetOptions<SendGridOptions>(SendGridOptions.SectionName);

			serviceCollection.AddSingleton<ISendGridClient>(_ => new SendGridClient(options.ApiKey));
			serviceCollection.AddScoped<IEmailSender, EmailSender>();

			return serviceCollection;
		}
	}
}
