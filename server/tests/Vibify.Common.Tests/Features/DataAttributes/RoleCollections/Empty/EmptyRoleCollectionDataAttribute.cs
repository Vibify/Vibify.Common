using Vibify.Common.Tests.Features.DataAttributes.RoleCollections.Base;

namespace Vibify.Common.Tests.Features.DataAttributes.RoleCollections.Empty;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class EmptyRoleCollectionDataAttribute : RoleCollectionDataAttribute
{
	protected EmptyRoleCollectionDataAttribute() : base(new EmptyRoleCollectionTransformer())
	{

	}
}
