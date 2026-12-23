using System.Net.Mime;

using Vibify.Common.Tests.Features.DataAttributes.FormFiles.Base;
using Vibify.Common.Tests.Features.Extensions;

namespace Vibify.Common.Tests.Features.DataAttributes.FormFiles.JpegDifferentCase;

internal class JpegDifferentCaseFormFileTransformer : IFormFileTransformer
{
	public IFormFile? Transform(IFormFile? value)
	{
		return DataFaker.GetFormFile(value!.FileName, value.GetContent(), DataFaker.GetDifferentCaseString(MediaTypeNames.Image.Jpeg));
	}
}
