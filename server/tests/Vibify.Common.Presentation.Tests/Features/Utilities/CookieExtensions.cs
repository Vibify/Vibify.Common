using Microsoft.Net.Http.Headers;

using Vibify.Common.Domain.Features.Common.Extensions;

namespace Vibify.Common.Presentation.Tests.Features.Utilities;

public static class CookieExtensions
{
	extension(SetCookieHeaderValue cookie)
	{
		public string GetStringValue()
		{
			return cookie.Value.ToString();
		}

		public bool IsEmpty()
		{
			return cookie.GetStringValue().IsNullOrEmptyOrWhiteSpace();
		}
	}
}
