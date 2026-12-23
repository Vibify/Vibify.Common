using Microsoft.AspNetCore.Http;

using Vibify.Common.Domain.Features.DateTimes.Abstractions;
using Vibify.Common.Domain.Features.Guids.Abstractions;
using Vibify.Common.Domain.Features.Images.Abstractions;
using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Common.Tests.Features.Assertions;

namespace Vibify.Common.Domain.Tests.Features.Assertions;

public static class MockAssertions
{
	extension(IGuidProvider guidProvider)
	{
		public void ShouldHaveReceivedOneNewStringGuid()
		{
			guidProvider.ShouldHaveReceivedOne().NewStringGuid();
		}
	}

	extension(IDateTimeProvider dateTimeProvider)
	{
		public void ShouldHaveReceivedOneGetOffsetUtcNow()
		{
			dateTimeProvider.ShouldHaveReceivedOne().GetOffsetUtcNow();
		}

		public void ShouldHaveReceivedOneGetOffsetUtcNow(int seconds)
		{
			dateTimeProvider.ShouldHaveReceivedOne().GetOffsetUtcNow(seconds);
		}
	}

	extension(IEventPublisher eventPublisher)
	{
		public async Task ShouldHaveReceivedOnePublishAsync<TEvent>(
			TEvent message,
			CancellationToken cancellationToken)
			where TEvent : class, IEventRequest
		{
			await eventPublisher.ShouldHaveReceivedOne().PublishAsync(message, cancellationToken);
		}

		public async Task ShouldHaveReceivedOnePublishRangeAsync<TEvent>(
			ICollection<TEvent> messages,
			CancellationToken cancellationToken)
			where TEvent : class, IEventRequest
		{
			await eventPublisher.ShouldHaveReceivedOne().PublishRangeAsync(messages, cancellationToken);
		}

		public async Task ShouldHaveReceivedZeroPublishRangeAsync<TEvent>(
			ICollection<TEvent> messages,
			CancellationToken cancellationToken)
			where TEvent : class, IEventRequest
		{
			await eventPublisher.ShouldHaveReceivedZero().PublishRangeAsync(messages, cancellationToken);
		}
	}

	extension(IImageHandler imageHandler)
	{
		public async Task ShouldHaveReceivedOneUploadAsync(
			IFormFile formFile,
			CancellationToken cancellationToken)
		{
			await imageHandler.ShouldHaveReceivedOne().UploadAsync(formFile, cancellationToken);
		}

		public async Task ShouldHaveReceivedOneUploadRangeAsync(
			ICollection<IFormFile> formFiles,
			CancellationToken cancellationToken)
		{
			await imageHandler.ShouldHaveReceivedOne().UploadRangeAsync(formFiles, cancellationToken);
		}

		public async Task ShouldHaveReceivedZeroUploadAsync(
			IFormFile formFile,
			CancellationToken cancellationToken)
		{
			await imageHandler.ShouldHaveReceivedZero().UploadAsync(formFile, cancellationToken);
		}

		public async Task ShouldHaveReceivedZeroUploadRangeAsync(
			ICollection<IFormFile> formFiles,
			CancellationToken cancellationToken)
		{
			await imageHandler.ShouldHaveReceivedZero().UploadRangeAsync(formFiles, cancellationToken);
		}
	}
}
