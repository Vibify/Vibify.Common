using Vibify.Common.Domain.Features.Common.Abstractions;

namespace Vibify.Common.Presentation.Features.Common.Models;

public record MainOptions(
	string BaseUrl) : IApplicationOptions
{
	public const string SectionName = "MainConfiguration";
}
