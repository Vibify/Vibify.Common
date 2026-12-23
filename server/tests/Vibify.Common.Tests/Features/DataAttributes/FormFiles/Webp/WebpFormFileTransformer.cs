using System.Net.Mime;

using Vibify.Common.Tests.Features.DataAttributes.FormFiles.Base;
using Vibify.Common.Tests.Features.Extensions;

namespace Vibify.Common.Tests.Features.DataAttributes.FormFiles.Webp;

internal class WebpFormFileTransformer : IFormFileTransformer
{
	public IFormFile? Transform(IFormFile? value)
	{
		return DataFaker.GetFormFile(value!.FileName, value.GetContent(), MediaTypeNames.Image.Webp);
	}
}
