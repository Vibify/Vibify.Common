using System.Linq.Expressions;

using Microsoft.AspNetCore.Http;

using Vibify.Common.Domain.Features.Exceptions.Utilities;
using Vibify.Common.Presentation.Features.Exceptions.Models;
using Vibify.Common.Presentation.Tests.Features.Assertions;
using Vibify.Common.Presentation.Tests.Features.Utilities;
using Vibify.Common.Tests.Features.Assertions;
using Vibify.Common.Tests.Features.DataAttributes.Base;

namespace Vibify.Common.Presentation.Tests.Features.Assertions;

public static class ProblemDetailsAssertions
{
	extension(ApplicationProblemDetails problemDetails)
	{
		internal void ShouldSatisfy(int statusCode)
		{
			problemDetails.ShouldSatisfy(d => d.Matches(statusCode));
		}

		internal void ShouldSatisfy(int statusCode, string errorMessage)
		{
			problemDetails.ShouldSatisfy(d => d.Matches(statusCode, errorMessage));
		}

		public void ShouldSatisfyInvalidValidation<TRequest, TProperty>(
			TRequest request,
			Expression<Func<TRequest, TProperty>> propertyExpression,
			IMessageTransformer<TProperty> messageTransformer)
		{
			problemDetails.ShouldSatisfy(d => d.Matches(
				StatusCodes.Status400BadRequest,
				CommonExceptionErrorMessages.GetInvalidValidation(),
				messageTransformer.Transform(propertyExpression, propertyExpression.Compile()(request))));
		}

		public void ShouldSatisfyBadRequest(string errorMessage)
		{
			problemDetails.ShouldSatisfy(StatusCodes.Status400BadRequest, errorMessage);
		}

		public void ShouldSatisfyUnauthorized()
		{
			problemDetails.ShouldSatisfy(StatusCodes.Status401Unauthorized);
		}

		public void ShouldSatisfyUnauthorized(string errorMessage)
		{
			problemDetails.ShouldSatisfy(StatusCodes.Status401Unauthorized, errorMessage);
		}

		public void ShouldSatisfyForbidden()
		{
			problemDetails.ShouldSatisfy(StatusCodes.Status403Forbidden);
		}

		public void ShouldSatisfyForbidden(string errorMessage)
		{
			problemDetails.ShouldSatisfy(StatusCodes.Status403Forbidden, errorMessage);
		}

		public void ShouldSatisfyNotFound(string errorMessage)
		{
			problemDetails.ShouldSatisfy(StatusCodes.Status404NotFound, errorMessage);
		}

		public void ShouldSatisfyConflict(string errorMessage)
		{
			problemDetails.ShouldSatisfy(StatusCodes.Status409Conflict, errorMessage);
		}
	}
}
