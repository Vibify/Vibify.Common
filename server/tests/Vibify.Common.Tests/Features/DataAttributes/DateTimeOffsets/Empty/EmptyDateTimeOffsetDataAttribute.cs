using Vibify.Common.Tests.Features.DataAttributes.DateTimeOffsets.Base;

namespace Vibify.Common.Tests.Features.DataAttributes.DateTimeOffsets.Empty;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class EmptyDateTimeOffsetDataAttribute : DateTimeOffsetDataAttribute
{
	protected EmptyDateTimeOffsetDataAttribute() : base(new EmptyDateTimeOffsetTransformer())
	{

	}
}
