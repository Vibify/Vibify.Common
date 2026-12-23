using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Common.Presentation.Features.Controllers.Models;

public class RateLimiterPolicyOptionsValidator : AbstractValidator<RateLimiterPolicyOptions>
{
	public RateLimiterPolicyOptionsValidator()
	{
		RuleFor(o => o.PermitLimit)
			.NotEmptyWithMessage();

		RuleFor(o => o.Window)
			.NotEmptyWithMessage();

		RuleFor(o => o.SegmentsPerWindow)
			.NotEmptyWithMessage();
	}
}
