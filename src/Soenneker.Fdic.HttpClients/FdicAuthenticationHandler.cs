using System;
using System.Net.Http;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Fdic.HttpClients;

internal sealed class FdicAuthenticationHandler(Uri origin, string? apiKey) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Uri uri = request.RequestUri ?? throw new InvalidOperationException("Missing API URI.");
        if (uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length != 0 ||
            Uri.Compare(uri, origin, UriComponents.SchemeAndServer, UriFormat.SafeUnescaped, StringComparison.OrdinalIgnoreCase) != 0)
            throw new InvalidOperationException("Refusing to send credentials outside the configured HTTPS origin.");

        if (string.IsNullOrWhiteSpace(apiKey) || uri.Query.TrimStart('?').Split('&').Any(part =>
                Uri.UnescapeDataString(part.Split('=', 2)[0]).Equals("api_key", StringComparison.OrdinalIgnoreCase)))
            return await base.SendAsync(request, cancellationToken);
        string query = uri.Query.TrimStart('?');
        request.RequestUri = new UriBuilder(uri) { Query = (query.Length == 0 ? "" : query + "&") + "api_key=" + Uri.EscapeDataString(apiKey) }.Uri;
        try
        {
            return await base.SendAsync(request, cancellationToken);
        }
        finally
        {
            request.RequestUri = uri;
        }
    }
}


