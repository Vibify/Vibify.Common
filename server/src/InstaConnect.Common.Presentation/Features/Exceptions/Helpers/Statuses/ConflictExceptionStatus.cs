namespace InstaConnect.Common.Presentation.Features.Exceptions.Helpers.Statuses;

internal class ConflictExceptionStatus : IBaseExceptionStatus
{
	public BaseExceptionStatus Status => BaseExceptionStatus.Conflict;

	public ApplicationProblemDetails GetApplicationProblemDetails(BaseException exception)
	{
		return new ApplicationProblemDetails
		{
			Status = StatusCodes.Status409Conflict,
			Detail = exception.Message,
		};
	}
}
