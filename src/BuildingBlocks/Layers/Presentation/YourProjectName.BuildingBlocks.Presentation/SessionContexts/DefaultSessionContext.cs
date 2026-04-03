using Microsoft.AspNetCore.Http;

namespace YourProjectName.BuildingBlocks.Presentation.SessionContexts;

public sealed class DefaultSessionContext(IHttpContextAccessor httpContextAccessor) : SessionContext(httpContextAccessor);
