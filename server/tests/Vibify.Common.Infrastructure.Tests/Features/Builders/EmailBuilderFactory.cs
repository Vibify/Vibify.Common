using Vibify.Common.Domain.Features.ValueObjects.Models;

namespace Vibify.Common.Infrastructure.Tests.Features.Builders;

public class EmailBuilderFactory
{
	public EmailBuilder Create(Email email)
	{
		return new(email);
	}
}
