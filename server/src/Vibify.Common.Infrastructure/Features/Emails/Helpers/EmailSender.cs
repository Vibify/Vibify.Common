using Microsoft.Extensions.Logging;

using SendGrid;
using SendGrid.Helpers.Mail;

using Vibify.Common.Domain.Features.Emails.Abstractions;
using Vibify.Common.Domain.Features.Emails.Models;
using Vibify.Common.Infrastructure.Features.Emails.Extensions;
using Vibify.Common.Infrastructure.Features.Emails.Models;

namespace Vibify.Common.Infrastructure.Features.Emails.Helpers;

internal class EmailSender : IEmailSender
{
	private readonly ILogger<EmailSender> _logger;
	private readonly ISendGridClient _sendGridClient;
	private readonly SendGridOptions _sendGridOptions;

	public EmailSender(
		ILogger<EmailSender> logger,
		ISendGridClient sendGridClient,
		SendGridOptions sendGridOptions)
	{
		_logger = logger;
		_sendGridClient = sendGridClient;
		_sendGridOptions = sendGridOptions;
	}

	public async Task SendAsync(SendEmailRequest request, CancellationToken cancellationToken)
	{
		var message = MailHelper.CreateSingleEmail(
			new EmailAddress(_sendGridOptions.Sender),
			new EmailAddress(request.Receiver),
			request.Subject,
			plainTextContent: null,
			request.Template);

		var response = await _sendGridClient.SendEmailAsync(message, cancellationToken);

		if (!response.IsSuccessStatusCode)
		{
			_logger.EmailNotSent(response.StatusCode, await response.Body.ReadAsStringAsync(cancellationToken));
		}
	}
}
