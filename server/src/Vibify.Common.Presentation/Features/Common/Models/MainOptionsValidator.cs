using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Common.Presentation.Features.Common.Models;

public class MainOptionsValidator : AbstractValidator<MainOptions>
{
	public MainOptionsValidator()
	{
		RuleFor(o => o.BaseUrl)
			.NotEmptyWithMessage();
	}
}
