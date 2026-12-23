using Vibify.Common.Domain.Features.AccessTokens.Models;
using Vibify.Common.Tests.Features.DataAttributes.RoleCollections.Base;

namespace Vibify.Common.Tests.Features.DataAttributes.RoleCollections.Empty;

internal class EmptyRoleCollectionTransformer : IRoleCollectionTransformer
{
	public ICollection<Role> Transform(ICollection<Role>? value)
	{
		return [];
	}
}
