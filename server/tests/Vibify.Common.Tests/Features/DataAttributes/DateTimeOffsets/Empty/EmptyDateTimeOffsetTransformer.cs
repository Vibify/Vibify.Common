using Vibify.Common.Tests.Features.DataAttributes.DateTimeOffsets.Base;

namespace Vibify.Common.Tests.Features.DataAttributes.DateTimeOffsets.Empty;

internal class EmptyDateTimeOffsetTransformer : IDateTimeOffsetTransformer
{
	public DateTimeOffset Transform(DateTimeOffset value)
	{
		return DateTimeOffset.MinValue;
	}
}

