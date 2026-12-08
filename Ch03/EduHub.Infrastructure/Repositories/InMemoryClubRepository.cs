using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure.Repositories;

/// <summary>Kho CLB lưu tạm trong bộ nhớ.</summary>
public class InMemoryClubRepository : IClubRepository
{
    // static: giữ dữ liệu qua các request dù repository đăng ký Scoped
    private static readonly List<Club> _clubs = new();

    public Task<IEnumerable<Club>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IEnumerable<Club>>(_clubs.ToList());

    public Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(_clubs.FirstOrDefault(c => c.Id == id));

    public Task AddAsync(Club club, CancellationToken ct = default)
    {
        _clubs.Add(club);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Club club, CancellationToken ct = default)
    {
        var index = _clubs.FindIndex(c => c.Id == club.Id);
        if (index < 0)
            throw new KeyNotFoundException($"Không tìm thấy club {club.Id}");
        _clubs[index] = club;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var removed = _clubs.RemoveAll(c => c.Id == id);
        if (removed == 0)
            throw new KeyNotFoundException($"Không tìm thấy club {id}");
        return Task.CompletedTask;
    }
}