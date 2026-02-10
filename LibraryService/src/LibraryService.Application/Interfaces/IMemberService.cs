using LibraryService.Application.Dtos.Members;

namespace LibraryService.Application.Interfaces;

public interface IMemberService
{
    Task<IReadOnlyList<MemberResponse>> GetAllAsync(CancellationToken ct = default);
    Task<MemberResponse?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<string> CreateAsync(CreateMemberRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}
