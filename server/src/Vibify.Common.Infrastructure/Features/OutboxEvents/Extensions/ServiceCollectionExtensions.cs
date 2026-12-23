using MongoDB.Bson.Serialization;

using Vibify.Common.Infrastructure.Features.Databases.Extensions;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Abstractions;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Helpers;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Helpers.Collections;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Helpers.Repositories;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Models;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Models.Entities;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Models.ValueObjects;

namespace Vibify.Common.Infrastructure.Features.OutboxEvents.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddOutboxEvents()
		{
			const string CollectionName = "outbox_events";

			serviceCollection.AddValidatedOptions<OutboxEventOptions>(OutboxEventOptions.SectionName);

			serviceCollection
				.AddScoped<IOutboxEventFactory, OutboxEventFactory>()
				.AddScoped<IOutboxEventCollection, OutboxEventCollection>()
				.AddScoped<IOutboxEventCommandRepository, OutboxEventCommandRepository>();

			serviceCollection.AddCollection<OutboxEvent, OutboxEventId>(CollectionName);

			BsonClassMap.TryRegisterClassMap<OutboxEvent>(cm =>
			{
				cm.MapIdMember(c => c.Id);

				cm.MapMember(c => c.Id);
				cm.MapMember(c => c.Topic);
				cm.MapMember(c => c.Key);
				cm.MapMember(c => c.Payload);
				cm.MapDateTimeMember(c => c.ExpiresAtUtc);
				cm.MapDateTimeMember(c => c.CreatedAtUtc);

				cm.MapCreator(c => new OutboxEvent(
					c.Id,
					c.Topic,
					c.Key,
					c.Payload,
					c.ExpiresAtUtc,
					c.CreatedAtUtc));

				cm.IgnoreExtraElements();
			});

			return serviceCollection;
		}
	}
}
