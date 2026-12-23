using MediatR;

using Vibify.Common.Application.Features.Requests.Abstractions;
using Vibify.Common.Tests.Features.Assertions;

namespace Vibify.Common.Application.Tests.Features.Assertions;

public static class MockAssertions
{
	extension(IApplicationSender sender)
	{
		public async Task ShouldHaveReceivedOneSendAsync<TRequest>(
			TRequest request,
			CancellationToken cancellationToken)
			where TRequest : IRequest
		{
			await sender.ShouldHaveReceivedOne().SendAsync(request, cancellationToken);
		}

		public async Task ShouldHaveReceivedOneSendAsync<TResponse>(
			IRequest<TResponse> request,
			CancellationToken cancellationToken)
		{
			await sender.ShouldHaveReceivedOne().SendAsync(request, cancellationToken);
		}
	}
}
