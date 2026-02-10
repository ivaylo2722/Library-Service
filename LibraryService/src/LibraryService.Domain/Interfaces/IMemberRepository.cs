using LibraryService.Domain.Entities;

namespace LibraryService.Domain.Interfaces;

public interface IMemberRepository
{
    Task<Member?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken ct = default);
    Task<string> CreateAsync(Member member, CancellationToken ct = default);
    Task<bool> UpdateAsync(Member member, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}
