using Microsoft.AspNetCore.Authorization;

using Vibify.Common.Domain.Features.AccessTokens.Models;

namespace Vibify.Common.Presentation.Features.Authorizations.Abstractions;

public interface IRolesRequirement : IAuthorizationRequirement
{
	public ICollection<Role> AllowedRoles { get; }
}
