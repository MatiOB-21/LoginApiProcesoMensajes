using ICCorp.Login.Domain.Entities;

namespace ICCorp.Login.Application.Interfaces;

/// <summary>
/// Repository interface for RegistroLogin aggregate
/// </summary>
public interface IRegistroLoginRepository
{
    /// <summary>
    /// Adds a new login registration record
    /// </summary>
    Task AddAsync(RegistroLogin registro, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a login registration by ID
    /// </summary>
    Task<RegistroLogin?> FindByIdAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets login registrations for a specific email
    /// </summary>
    Task<IEnumerable<RegistroLogin>> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}



