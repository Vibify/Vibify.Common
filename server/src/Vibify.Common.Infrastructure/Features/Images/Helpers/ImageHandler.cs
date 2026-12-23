using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

using Microsoft.AspNetCore.Http;

using Vibify.Common.Domain.Features.Exceptions.Exceptions;
using Vibify.Common.Domain.Features.Images.Abstractions;
using Vibify.Common.Domain.Features.Mappers.Abstractions;

using Url = Vibify.Common.Domain.Features.ValueObjects.Models.Url;

namespace Vibify.Common.Infrastructure.Features.Images.Helpers;

internal class ImageHandler : IImageHandler
{
	private readonly Cloudinary _cloudinary;
	private readonly IApplicationMapper _mapper;

	public ImageHandler(
		Cloudinary cloudinary,
		IApplicationMapper mapper)
	{
		_cloudinary = cloudinary;
		_mapper = mapper;
	}

	public async Task<Url> UploadAsync(IFormFile formFile, CancellationToken cancellationToken)
	{
		var serviceRequest = _mapper.Map<ImageUploadParams>(formFile);
		var serviceResponse = await _cloudinary.UploadAsync(serviceRequest, cancellationToken);

		if (serviceResponse.Error != null)
		{
			throw new BadRequestException(serviceResponse.Error.Message);
		}

		var response = _mapper.Map<Url>(serviceResponse);

		return response;
	}

	public async Task<ICollection<Url>> UploadRangeAsync(ICollection<IFormFile> formFiles, CancellationToken cancellationToken)
	{
		var response = await Task.WhenAll(formFiles.Select(formFile => UploadAsync(formFile, cancellationToken)));

		return response;
	}
}
