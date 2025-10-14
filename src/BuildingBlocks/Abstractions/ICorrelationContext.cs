namespace ICCorp.Login.BuildingBlocks.Abstractions;

/// <summary>
/// Provides access to the correlation ID for the current request/operation
/// </summary>
public interface ICorrelationContext
{
    /// <summary>
    /// Gets the correlation ID for the current operation
    /// </summary>
    string CorrelationId { get; }
}



