using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.Base;
using Vibify.Common.Tests.Features.Extensions;

namespace Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.TooMany;

internal class TooManyFormFileCollectionTransformer : IFormFileCollectionTransformer
{
	private readonly int _maxCount;

	public TooManyFormFileCollectionTransformer(int maxCount)
	{
		_maxCount = maxCount;
	}

	public ICollection<IFormFile> Transform(ICollection<IFormFile>? value)
	{
		var length = value!.First().GetContent().Length;

		return [.. value!, .. Enumerable.Range(default, _maxCount.Increment())
			.Select(_ => DataFaker.GetFormFile(length))];
	}
}
