using Vibify.Common.Domain.Features.Entities.Abstractions;
using Vibify.Common.Infrastructure.Features.Databases.Abstractions;
using Vibify.Common.Tests.Features.Utilities;

namespace Vibify.Common.Infrastructure.Tests.Features.Utilities;

public static class MockSetups
{
	extension<TEntity, TEntityId>(IMongoDbFluent<TEntity, TEntityId> fluent)
		where TEntity : ICreatable, IEntityWithId<TEntityId>
		where TEntityId : IEntityId
	{
		public void SetupAnyAsync(
			bool exists,
			CancellationToken cancellationToken)
		{
			fluent.AnyAsync(cancellationToken).ReturnsTaskResponse(exists);
		}

		public void SetupGetCountAsync(
			long count,
			CancellationToken cancellationToken)
		{
			fluent.GetCountAsync(cancellationToken).ReturnsTaskResponse(count);
		}

		public void SetupFirstOrDefaultAsync(
			TEntity? entity,
			CancellationToken cancellationToken)
		{
			fluent.FirstOrDefaultAsync(cancellationToken).ReturnsTaskResponse(entity);
		}

		public void SetupToListAsync(
			ICollection<TEntity> entities,
			CancellationToken cancellationToken)
		{
			fluent.ToListAsync(cancellationToken).ReturnsTaskResponse(entities);
		}
	}

	extension<TEntity>(IMongoDbResponseFluent<TEntity> fluent)
		where TEntity : ICreatable
	{
		public void SetupFirstOrDefaultAsync(
			TEntity? entity,
			CancellationToken cancellationToken)
		{
			fluent.FirstOrDefaultAsync(cancellationToken).ReturnsTaskResponse(entity);
		}

		public void SetupToListAsync(
			ICollection<TEntity> entities,
			CancellationToken cancellationToken)
		{
			fluent.ToListAsync(cancellationToken).ReturnsTaskResponse(entities);
		}
	}
}
