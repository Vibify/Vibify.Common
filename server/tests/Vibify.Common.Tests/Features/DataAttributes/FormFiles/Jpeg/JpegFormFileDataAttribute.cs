using Vibify.Common.Tests.Features.DataAttributes.FormFiles.Base;

namespace Vibify.Common.Tests.Features.DataAttributes.FormFiles.Jpeg;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class JpegFormFileDataAttribute : FormFileDataAttribute
{
	protected JpegFormFileDataAttribute() : base(new JpegFormFileTransformer())
	{

	}
}
