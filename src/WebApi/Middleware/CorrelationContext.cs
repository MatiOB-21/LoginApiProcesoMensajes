using ICCorp.Login.BuildingBlocks.Abstractions;

namespace ICCorp.Login.WebApi.Middleware;

/// <summary>
/// Implementation of ICorrelationContext using HttpContext
/// </summary>
public class CorrelationContext : ICorrelationContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CorrelationContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string CorrelationId =>
        _httpContextAccessor.HttpContext?.Items["CorrelationId"]?.ToString() 
        ?? Guid.NewGuid().ToString();
}



