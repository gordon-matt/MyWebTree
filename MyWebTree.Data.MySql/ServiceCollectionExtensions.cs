using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MyWebTree.Data.MySql;

/// <summary>Registers MySQL as the database MyWebTree reads and writes. Table names are prefixed.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Stores MyWebTree families in MySQL.</summary>
        /// <param name="connectionString">The MySQL connection string.</param>
        /// <param name="serverVersion">
        /// Optional MySQL or MariaDB version. Blank uses <c>Database__ServerVersion</c>, then the latest supported MySQL version.
        /// Use <c>mariadb</c> or a value such as <c>10.11.6-mariadb</c> for MariaDB.
        /// </param>
        /// <returns>The same collection, so registration can be chained.</returns>
        /// <exception cref="ArgumentException">The connection string is missing or blank.</exception>
        /// <remarks>Replaces any factory already registered. Register exactly one database.</remarks>
        public IServiceCollection AddMyWebTreeMySql(string connectionString, string? serverVersion = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            MySqlServerVersions.ApplyConfigured(serverVersion);

            services.RemoveAll<IMyWebTreeDbContextFactory>();
            services.AddSingleton<IMyWebTreeDbContextFactory>(new MyWebTreeDbContextFactory(connectionString, serverVersion));

            return services;
        }
    }
}
