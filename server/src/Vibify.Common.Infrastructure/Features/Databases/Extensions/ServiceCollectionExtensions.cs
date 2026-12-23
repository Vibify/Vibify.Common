using System.Reflection;

using MongoDB.Bson.Serialization.Conventions;

using Vibify.Common.Application.Features.Databases.Abstractions;
using Vibify.Common.Infrastructure.Features.Common.Extensions;
using Vibify.Common.Infrastructure.Features.Databases.Helpers;
using Vibify.Common.Infrastructure.Features.Databases.Helpers.Conventions;
using Vibify.Common.Infrastructure.Features.Databases.Helpers.SortOrders;
using Vibify.Common.Infrastructure.Features.Databases.Models;

namespace Vibify.Common.Infrastructure.Features.Databases.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddCollection<TEntity, TEntityId>(string name)
			where TEntity : IEntity, IEntityWithId<TEntityId>
			where TEntityId : IEntityId
		{
			serviceCollection
				.AddScoped(sp => sp.GetRequiredService<IMongoDatabase>().GetCollection<TEntity>(name))
				.AddScoped<IMongoDbCollectionHandler<TEntity, TEntityId>, MongoDbCollectionHandler<TEntity, TEntityId>>();

			return serviceCollection;
		}

		public IServiceCollection AddDatabases(IConfiguration configuration, params Assembly[] assemblies)
		{
			const string ConventionName = "ApplicationConventionPack";

			serviceCollection.AddValidatedOptions<MongoOptions>(MongoOptions.SectionName);
			var options = configuration.GetOptions<MongoOptions>(MongoOptions.SectionName);

			serviceCollection.AddSingleton<IMongoClient>(_ =>
				new MongoClient(options.ConnectionString));

			serviceCollection.AddSingleton(sp =>
				sp.GetRequiredService<IMongoClient>()
				  .GetDatabase(options.Name));

			serviceCollection
				.AddScoped<IPaginator, Paginator>()
				.AddScoped<IUnitOfWork, UnitOfWork>()
				.AddScoped<ISessionHandler, SessionHandler>()
				.AddScoped<IMongoDbFluentHandlerFactory, MongoDbFluentHandlerFactory>();

			serviceCollection
				.AddScoped<ISortOrdererFactory, SortOrdererFactory>()
				.AddImplementationsOf<ISortOrderer>(CommonInfrastructureReference.Assembly);

			serviceCollection
				.AddScoped<IDatabaseInitializer, DatabaseInitializer>()
				.AddImplementationsOf<IMongoDbCollectionInitializer>(assemblies);

			serviceCollection
				.AddScoped<IDatabaseSeeder, DatabaseSeeder>()
				.AddImplementationsOf<IMongoDbCollectionSeeder>(assemblies);

			var conventionPack = new ConventionPack
			{
				new SnakeCaseElementNameConvention(),
				new IgnoreExtraElementsConvention(true)
			};

			ConventionRegistry.Register(ConventionName, conventionPack, t => true);

			serviceCollection.AddHealthChecks()
				 .AddMongoDb(sp => sp.GetRequiredService<IMongoClient>(),
							 _ => options.Name);

			return serviceCollection;
		}
	}
}
