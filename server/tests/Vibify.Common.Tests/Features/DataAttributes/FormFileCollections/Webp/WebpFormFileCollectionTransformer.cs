using System.Net.Mime;

using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.Base;
using Vibify.Common.Tests.Features.Extensions;

namespace Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.Webp;

internal class WebpFormFileCollectionTransformer : IFormFileCollectionTransformer
{
	public ICollection<IFormFile> Transform(ICollection<IFormFile>? value)
	{
		return [.. value!.Select(formFile => DataFaker.GetFormFile(formFile.FileName, formFile.GetContent(), MediaTypeNames.Image.Webp))];
	}
}
