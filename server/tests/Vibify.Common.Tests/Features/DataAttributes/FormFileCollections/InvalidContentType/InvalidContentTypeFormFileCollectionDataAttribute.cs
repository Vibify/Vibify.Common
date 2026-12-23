using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.Base;

namespace Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.InvalidContentType;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class InvalidContentTypeFormFileCollectionDataAttribute : FormFileCollectionDataAttribute
{
	protected InvalidContentTypeFormFileCollectionDataAttribute() : base(new InvalidContentTypeFormFileCollectionTransformer())
	{

	}
}
