using System.Security.Claims;

using Vibify.Common.Domain.Features.AccessTokens.Models;

namespace Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;

public interface IBaseAccessTokenGenerator
{
	public AccessToken Generate(IEnumerable<Claim> claims);
}
