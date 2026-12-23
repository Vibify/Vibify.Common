namespace Vibify.Common.Infrastructure.Features.Databases.Abstractions;

public interface IMongoDbCollectionInitializer
{
	public Task InitializeAsync(CancellationToken cancellationToken);
}
