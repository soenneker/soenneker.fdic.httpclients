using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Fdic.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Fdic.
/// </summary>
public interface IFdicOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the shared HTTP client for Fdic requests with optional Fdic:ApiKey authentication.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}


