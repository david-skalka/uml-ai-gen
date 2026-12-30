using System.Net.Http.Headers;

namespace UmlAiGen.Services;

public sealed class BearerTokenHandler(IdentityService identity) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(identity.Token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", identity.Token);

        return base.SendAsync(request, cancellationToken);
    }
}