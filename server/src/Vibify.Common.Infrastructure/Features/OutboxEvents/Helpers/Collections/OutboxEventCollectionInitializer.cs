using Vibify.Common.Infrastructure.Features.Databases.Extensions;
using Vibify.Common.Infrastructure.Features.Databases.Helpers;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Models.Entities;

namespace Vibify.Common.Infrastructure.Features.OutboxEvents.Helpers.Collections;

internal class OutboxEventCollectionInitializer : MongoDbCollectionInitializer<OutboxEvent>
{
	public OutboxEventCollectionInitializer(IMongoCollection<OutboxEvent> collection)
		: base(
			collection,
			[
				Builders<OutboxEvent>.IndexKeys.Ascending(c => c.ExpiresAtUtc).ToIndex().WithExpiration()
			])
	{
	}
}
