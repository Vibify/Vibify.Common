using Vibify.Common.Infrastructure.Features.OutboxEvents.Models.Entities;

namespace Vibify.Common.Infrastructure.Features.OutboxEvents.Abstractions;

public interface IOutboxEventCollection
{
	public Task AddAsync(
		OutboxEvent entity,
		CancellationToken cancellationToken);

	public Task AddRangeAsync(
		IEnumerable<OutboxEvent> entities,
		CancellationToken cancellationToken);
}
