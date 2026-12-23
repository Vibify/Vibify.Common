using Vibify.Common.Domain.Features.AccessTokens.Utilities;

namespace Vibify.Common.Presentation.Features.Controllers.Helpers.FromClaim;

[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property, AllowMultiple = false)]
public sealed class UserIdFromClaimAttribute : FromClaimAttribute
{
	public UserIdFromClaimAttribute() : base(DefaultClaims.Id)
	{

	}
}
