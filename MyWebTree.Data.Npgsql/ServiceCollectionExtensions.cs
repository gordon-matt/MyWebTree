using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MyWebTree.Data.Npgsql;

/// <summary>Registers PostgreSQL as the database MyWebTree reads and writes. Tables live in the webtree schema.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Stores MyWebTree families in PostgreSQL.</summary>
        /// <param name="connectionString">The PostgreSQL connection string.</param>
        /// <returns>The same collection, so registration can be chained.</returns>
        /// <exception cref="ArgumentException">The connection string is missing or blank.</exception>
        /// <remarks>Replaces any factory already registered. Register exactly one database.</remarks>
        public IServiceCollection AddMyWebTreeNpgsql(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.RemoveAll<IMyWebTreeDbContextFactory>();
            services.AddSingleton<IMyWebTreeDbContextFactory>(new MyWebTreeDbContextFactory(connectionString));

            return services;
        }
    }
}
