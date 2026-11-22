using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MyWebTree.Data.Sql;

/// <summary>Registers SQL Server as the database MyWebTree reads and writes. Tables live in the webtree schema.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Stores MyWebTree families in SQL Server.</summary>
        /// <param name="connectionString">The SQL Server connection string.</param>
        /// <returns>The same collection, so registration can be chained.</returns>
        /// <exception cref="ArgumentException">The connection string is missing or blank.</exception>
        /// <remarks>Replaces any factory already registered. Register exactly one database.</remarks>
        public IServiceCollection AddMyWebTreeSqlServer(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.RemoveAll<IMyWebTreeDbContextFactory>();
            services.AddSingleton<IMyWebTreeDbContextFactory>(new MyWebTreeDbContextFactory(connectionString));

            return services;
        }
    }
}
