using Vibify.Common.Application.Features.AccessTokens.Models;
using Vibify.Common.Presentation.Features.AccessTokens.Models.Responses;

namespace Vibify.Common.Presentation.Features.AccessTokens.Mappings;

internal class AccessTokenPresentationMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<AccessTokenCommandResponse, AccessTokenApiResponse>()
			.ConstructUsing(src => new(
				src.Value,
				src.ExpiresAtUtc));
	}
}
