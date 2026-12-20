using Localize;
using Microsoft.Extensions.DependencyInjection;

namespace MyWebTree.Components;

/// <summary>Registers the family chart's language packs.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the chart's language packs. A host that already called <c>AddLocalize</c> keeps that localizer.
        /// Pair with request localization so the chart follows the visitor's culture.
        /// </summary>
        /// <returns>The same collection.</returns>
        public IServiceCollection AddMyWebTreeComponents()
        {
            services.AddLocalize(isLibrary: true);
            return services;
        }
    }
}
