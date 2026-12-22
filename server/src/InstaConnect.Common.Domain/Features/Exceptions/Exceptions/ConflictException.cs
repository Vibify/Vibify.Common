namespace InstaConnect.Common.Domain.Features.Exceptions.Exceptions;

public class ConflictException : BaseException
{
	public ConflictException(string message) : base(message, BaseExceptionStatus.Conflict)
	{
	}

	public ConflictException(string message, Exception exception) : base(message, BaseExceptionStatus.Conflict, exception)
	{
	}
}
