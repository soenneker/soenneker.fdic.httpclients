using System;
using System.Net.Http;
using Soenneker.Fdic.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Fdic.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FdicOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IFdicOpenApiHttpClient _httpclient;

    public FdicOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IFdicOpenApiHttpClient>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task UsesProviderOrigin()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress!.AbsoluteUri.TrimEnd('/')).IsEqualTo("https://api.fdic.gov/banks");
    }

    [Test]
    public async System.Threading.Tasks.Task RestrictsKeyToConfiguredOrigin()
    {
        var origin = new Uri("https://api.fdic.gov/banks/");
        var capture = new CaptureHandler();
        using var client = new HttpClient(new FdicAuthenticationHandler(origin, "test-key") { InnerHandler = capture }) { BaseAddress = origin };
        using HttpResponseMessage response = await client.GetAsync("test?limit=5");
        await Assert.That(capture.Query).IsEqualTo("?limit=5&api_key=test-key");
        await Assert.That(() => client.GetAsync("https://example.org/test")).Throws<InvalidOperationException>();
    }
}
