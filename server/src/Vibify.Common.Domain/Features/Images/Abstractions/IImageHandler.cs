using Microsoft.AspNetCore.Http;

using Vibify.Common.Domain.Features.ValueObjects.Models;

namespace Vibify.Common.Domain.Features.Images.Abstractions;

public interface IImageHandler
{
	public Task<Url> UploadAsync(IFormFile formFile, CancellationToken cancellationToken);

	public Task<ICollection<Url>> UploadRangeAsync(ICollection<IFormFile> formFiles, CancellationToken cancellationToken);
}
