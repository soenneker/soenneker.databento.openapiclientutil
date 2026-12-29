using System.Threading.Tasks;
using Soenneker.Databento.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Databento.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class DatabentoOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IDatabentoOpenApiClientUtil _openapiclientutil;

    public DatabentoOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IDatabentoOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.MetadataList_schemas.ToGetRequestInformation(q => q.QueryParameters.Dataset = "XNAS.ITCH");
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/metadata.list_schemas?dataset=XNAS.ITCH");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
