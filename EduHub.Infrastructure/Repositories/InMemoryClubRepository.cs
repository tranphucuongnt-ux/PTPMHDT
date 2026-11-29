using System.Collections.Concurrent;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure.Repositories;

public class InMemoryClubRepository : IClubRepository
{
    private readonly ConcurrentDictionary<Guid, Club> _clubs = new();

    public Task<IEnumerable<Club>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IEnumerable<Club>>(_clubs.Values.ToList());

    public Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _clubs.TryGetValue(id, out var club);
        return Task.FromResult(club);
    }

    public Task AddAsync(Club club, CancellationToken ct = default)
    {
        _clubs[club.Id] = club;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Club club, CancellationToken ct = default)
    {
        if (!_clubs.ContainsKey(club.Id))
            throw new KeyNotFoundException($"Club with id {club.Id} was not found.");

        _clubs[club.Id] = club;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        if (!_clubs.TryRemove(id, out _))
            throw new KeyNotFoundException($"Club with id {id} was not found.");

        return Task.CompletedTask;
    }
}