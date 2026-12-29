using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Databento.HttpClients.Registrars;
using Soenneker.Databento.OpenApiClientUtil.Abstract;

namespace Soenneker.Databento.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class DatabentoOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="DatabentoOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddDatabentoOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddDatabentoOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IDatabentoOpenApiClientUtil, DatabentoOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="DatabentoOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddDatabentoOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddDatabentoOpenApiHttpClientAsSingleton()
                .TryAddScoped<IDatabentoOpenApiClientUtil, DatabentoOpenApiClientUtil>();

        return services;
    }
}
