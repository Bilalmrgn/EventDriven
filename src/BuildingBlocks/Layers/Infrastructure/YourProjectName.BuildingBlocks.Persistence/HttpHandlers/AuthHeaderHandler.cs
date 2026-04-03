using System.Net.Http.Headers;
using CSharpEssentials;
using YourProjectName.BuildingBlocks.Application.Shared.Abstractions;
using YourProjectName.BuildingBlocks.Application.Shared.Constants;

namespace YourProjectName.BuildingBlocks.Persistence.HttpHandlers;
public sealed class AuthHeaderHandler(
    ISessionContext sessionContext) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Maybe<string> accessToken = sessionContext.AccessToken;
        Maybe<string> tenantId = sessionContext.TenantId;

        accessToken.Execute(token => request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token));
        tenantId.Execute(tenantId => request.Headers.Add(CustomHeaderNames.TenantId, tenantId));

        return base.SendAsync(request, cancellationToken);
    }
}
