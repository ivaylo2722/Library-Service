using LibraryService.Application.Dtos.Members;
using LibraryService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Api.Controllers;

[ApiController]
[Route("api/members")]
public sealed class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MemberResponse>>> GetAll(CancellationToken ct)
        => Ok(await _memberService.GetAllAsync(ct));

    [HttpGet("{id}")]
    public async Task<ActionResult<MemberResponse>> GetById([FromRoute] string id, CancellationToken ct)
    {
        var member = await _memberService.GetByIdAsync(id, ct);
        return member is null ? NotFound() : Ok(member);
    }

    [HttpPost]
    public async Task<ActionResult<object>> Create([FromBody] CreateMemberRequest request, CancellationToken ct)
    {
        var id = await _memberService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete([FromRoute] string id, CancellationToken ct)
    {
        var deleted = await _memberService.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
