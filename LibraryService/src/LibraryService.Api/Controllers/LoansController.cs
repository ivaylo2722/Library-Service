using LibraryService.Application.Dtos.Loans;
using LibraryService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Api.Controllers;

[ApiController]
[Route("api/loans")]
public sealed class LoansController : ControllerBase
{
    private readonly ILoanBusinessService _loanBusinessService;

    public LoansController(ILoanBusinessService loanBusinessService)
    {
        _loanBusinessService = loanBusinessService;
    }

    [HttpPost("borrow")]
    public async Task<ActionResult<LoanRecordResponse>> Borrow([FromBody] BorrowBookRequest request, CancellationToken ct)
    {
        var result = await _loanBusinessService.BorrowAsync(request, ct);
        return Ok(result);
    }

    [HttpPost("return")]
    public async Task<ActionResult> Return([FromBody] ReturnBookRequest request, CancellationToken ct)
    {
        var ok = await _loanBusinessService.ReturnAsync(request, ct);
        return ok ? Ok(new { success = true }) : StatusCode(500, new { success = false });
    }
}
