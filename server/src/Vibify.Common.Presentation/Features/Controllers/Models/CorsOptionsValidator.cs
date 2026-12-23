using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Common.Presentation.Features.Controllers.Models;

public class CorsOptionsValidator : AbstractValidator<CorsOptions>
{
	public CorsOptionsValidator()
	{
		RuleFor(o => o.AllowedOrigins)
			.NotEmptyWithMessage();
	}
}
