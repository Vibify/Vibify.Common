using Microsoft.AspNetCore.Authorization;

using Vibify.Common.Presentation.Features.Authorizations.Abstractions;
using Vibify.Common.Presentation.Features.Authorizations.Extensions;

namespace Vibify.Common.Presentation.Features.Authorizations.Helpers;

internal class RolesAuthorizationHandler : AuthorizationHandler<IRolesRequirement>
{
	protected override async Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		IRolesRequirement requirement)
	{
		if (context.User.HasAnyRole(requirement.AllowedRoles))
		{
			context.Succeed(requirement);
		}
	}
}
