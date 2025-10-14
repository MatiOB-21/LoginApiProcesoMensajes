using ICCorp.Login.Application.Interfaces;
using ICCorp.Login.Domain.Entities;
using ICCorp.Login.Infrastructure.Persistence;
using MongoDB.Driver;

namespace ICCorp.Login.Infrastructure.Repositories;

/// <summary>
/// MongoDB implementation of RegistroLogin repository
/// </summary>
public class RegistroLoginRepository : IRegistroLoginRepository
{
    private readonly IMongoCollection<RegistroLogin> _collection;

    public RegistroLoginRepository(MongoDbContext context)
    {
        _collection = context.GetCollection<RegistroLogin>();
    }

    public async Task AddAsync(RegistroLogin registro, CancellationToken cancellationToken = default)
    {
        await _collection.InsertOneAsync(registro, cancellationToken: cancellationToken);
    }

    public async Task<RegistroLogin?> FindByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<RegistroLogin>.Filter.Eq(r => r.Id, id);
        return await _collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<RegistroLogin>> GetByEmailAsync(
        string email, 
        CancellationToken cancellationToken = default)
    {
        var filter = Builders<RegistroLogin>.Filter.Eq(r => r.Email, email);
        return await _collection.Find(filter)
            .SortByDescending(r => r.Fecha)
            .ToListAsync(cancellationToken);
    }
}



