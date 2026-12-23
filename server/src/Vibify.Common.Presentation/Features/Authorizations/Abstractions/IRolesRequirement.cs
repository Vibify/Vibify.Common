using Vibify.Common.Domain.Features.AccessTokens.Models;

using Microsoft.AspNetCore.Authorization;

namespace Vibify.Common.Presentation.Features.Authorizations.Abstractions;

public interface IRolesRequirement : IAuthorizationRequirement
{
	public ICollection<Role> AllowedRoles { get; }
}
