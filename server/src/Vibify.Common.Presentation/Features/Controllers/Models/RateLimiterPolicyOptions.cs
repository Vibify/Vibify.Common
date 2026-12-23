using Vibify.Common.Domain.Features.Common.Abstractions;

namespace Vibify.Common.Presentation.Features.Controllers.Models;

public record RateLimiterPolicyOptions(
	int PermitLimit,
	TimeSpan Window,
	int SegmentsPerWindow) : IApplicationOptions
{
	public const string SectionName = "RateLimiterPolicyConfiguration";
}
