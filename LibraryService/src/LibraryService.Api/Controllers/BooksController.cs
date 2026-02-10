using LibraryService.Application.Dtos.Books;
using LibraryService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Api.Controllers;

[ApiController]
[Route("api/books")]
public sealed class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BookResponse>>> GetAll(CancellationToken ct)
        => Ok(await _bookService.GetAllAsync(ct));

    [HttpGet("{id}")]
    public async Task<ActionResult<BookResponse>> GetById([FromRoute] string id, CancellationToken ct)
    {
        var book = await _bookService.GetByIdAsync(id, ct);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<object>> Create([FromBody] CreateBookRequest request, CancellationToken ct)
    {
        var id = await _bookService.CreateAsync(request, ct);

        // request/response style similar to "AddCar endpoint" requirement
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update([FromRoute] string id, [FromBody] UpdateBookRequest request, CancellationToken ct)
    {
        var updated = await _bookService.UpdateAsync(id, request, ct);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete([FromRoute] string id, CancellationToken ct)
    {
        var deleted = await _bookService.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
