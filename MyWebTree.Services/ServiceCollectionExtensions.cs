using Localize;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MyWebTree.Services;

/// <summary>Registers the family tree service against MyWebTree's own database factory.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers MyWebTree services and Extenso repositories bound to <see cref="IMyWebTreeDbContextFactory"/>.
        /// Add a database as well: <c>AddMyWebTreeSqlite()</c>, <c>AddMyWebTreeSqlServer()</c>,
        /// <c>AddMyWebTreeNpgsql()</c>, or <c>AddMyWebTreeMySql()</c>.
        /// A replacement for <see cref="IFamilyTreeService"/> must be registered before this call.
        /// Calling this again replaces the MyWebTree repositories and adds another database initializer.
        /// </summary>
        /// <param name="configure">Optional changes applied after configuration is bound. May be <see langword="null"/>.</param>
        /// <returns>The same collection, so registration can be chained.</returns>
        public IServiceCollection AddMyWebTreeServices(Action<MyWebTreeOptions>? configure = null)
        {
            var optionsBuilder = services.AddOptions<MyWebTreeOptions>().BindConfiguration(MyWebTreeOptions.SectionName);
            if (configure is not null)
            {
                optionsBuilder.Configure(configure);
            }

            services.AddMyWebTreeRepository<FamilyTree>();
            services.AddMyWebTreeRepository<Person>();
            services.AddMyWebTreeRepository<PersonRelationship>();
            services.AddMyWebTreeRepository<ParentSet>();
            services.AddMyWebTreeRepository<ParentSetMember>();

            services.TryAddScoped<IFamilyTreeService, FamilyTreeService>();
            services.AddHostedService<Hosting.MyWebTreeDatabaseInitializer>();
            services.AddLocalize(isLibrary: true);
            return services;
        }

        private void AddMyWebTreeRepository<TEntity>()
            where TEntity : class, IEntity
        {
            // Replace, so a host that calls AddEntityFrameworkRepository() for its own context
            // does not leave MyWebTree reading the wrong database.
            services.Replace(ServiceDescriptor.Singleton<IRepository<TEntity>>(
                sp => new EntityFrameworkRepository<TEntity>(sp.GetRequiredService<IMyWebTreeDbContextFactory>())));
        }
    }
}
