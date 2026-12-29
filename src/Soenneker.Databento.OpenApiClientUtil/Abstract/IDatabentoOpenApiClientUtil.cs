using Soenneker.Databento.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Databento.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IDatabentoOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Databento client.</summary>
    ValueTask<DatabentoOpenApiClient> Get(CancellationToken cancellationToken = default);
}
