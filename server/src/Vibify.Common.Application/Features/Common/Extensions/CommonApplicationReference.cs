using System.Reflection;

namespace Vibify.Common.Application.Features.Common.Extensions;

public static class CommonApplicationReference
{
	public static readonly Assembly Assembly = typeof(CommonApplicationReference).Assembly;
}
