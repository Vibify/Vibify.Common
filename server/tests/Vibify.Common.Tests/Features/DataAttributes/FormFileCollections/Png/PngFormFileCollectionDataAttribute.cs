using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.Base;

namespace Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.Png;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class PngFormFileCollectionDataAttribute : FormFileCollectionDataAttribute
{
	protected PngFormFileCollectionDataAttribute() : base(new PngFormFileCollectionTransformer())
	{

	}
}
