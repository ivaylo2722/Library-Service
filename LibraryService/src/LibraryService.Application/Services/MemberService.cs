using LibraryService.Application.Dtos.Members;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using LibraryService.Domain.Interfaces;
using MapsterMapper;

namespace LibraryService.Application.Services;

public sealed class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<MemberResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var members = await _memberRepository.GetAllAsync(ct);
        return members.Select(_mapper.Map<MemberResponse>).ToList();
    }

    public async Task<MemberResponse?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var member = await _memberRepository.GetByIdAsync(id, ct);
        return member is null ? null : _mapper.Map<MemberResponse>(member);
    }

    public Task<string> CreateAsync(CreateMemberRequest request, CancellationToken ct = default)
    {
        var member = new Member
        {
            FullName = request.FullName,
            Email = request.Email
        };

        return _memberRepository.CreateAsync(member, ct);
    }

    public Task<bool> DeleteAsync(string id, CancellationToken ct = default) =>
        _memberRepository.DeleteAsync(id, ct);
}
