using Vibify.Common.Domain.Features.Emails.Models;

namespace Vibify.Common.Domain.Features.Emails.Abstractions;

public interface IEmailSender
{
	public Task SendAsync(SendEmailRequest request, CancellationToken cancellationToken);
}
