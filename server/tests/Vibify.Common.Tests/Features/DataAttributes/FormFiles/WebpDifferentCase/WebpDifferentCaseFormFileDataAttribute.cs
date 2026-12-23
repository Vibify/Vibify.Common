using Vibify.Common.Tests.Features.DataAttributes.FormFiles.Base;

namespace Vibify.Common.Tests.Features.DataAttributes.FormFiles.WebpDifferentCase;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class WebpDifferentCaseFormFileDataAttribute : FormFileDataAttribute
{
	protected WebpDifferentCaseFormFileDataAttribute() : base(new WebpDifferentCaseFormFileTransformer())
	{

	}
}
