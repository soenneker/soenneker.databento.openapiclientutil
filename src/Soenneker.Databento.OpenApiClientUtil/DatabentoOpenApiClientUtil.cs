using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Databento.HttpClients.Abstract;
using Soenneker.Databento.OpenApiClientUtil.Abstract;
using Soenneker.Databento.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Databento.OpenApiClientUtil;

public sealed class DatabentoOpenApiClientUtil : IDatabentoOpenApiClientUtil
{
    private readonly AsyncSingleton<DatabentoOpenApiClient> _client;

    public DatabentoOpenApiClientUtil(IDatabentoOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<DatabentoOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new DatabentoOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<DatabentoOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
