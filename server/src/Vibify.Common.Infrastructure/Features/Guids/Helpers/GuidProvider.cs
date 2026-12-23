using Vibify.Common.Domain.Features.Guids.Abstractions;

namespace Vibify.Common.Infrastructure.Features.Guids.Helpers;

public class GuidProvider : IGuidProvider
{
	public string NewStringGuid()
	{
		return Guid.NewGuid().ToString();
	}
}
