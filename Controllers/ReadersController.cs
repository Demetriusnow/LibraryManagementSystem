using Library.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers;

[ApiController]
[Route("api/readers")]
public class ReadersController : ApiControllerBase
{
    private readonly IReaderService _readerService;

    public ReadersController(IReaderService readerService)
    {
        _readerService = readerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetReaders()
    {
        var readers = await _readerService.GetReadersAsync();
        return Ok(readers);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetReaderById(int id)
    {
        var reader = await _readerService.GetReaderByIdAsync(id);

        if (reader is null)
        {
            return NotFound(new { error = "Reader was not found." });
        }

        return Ok(reader);
    }

    [HttpPost]
    public Task<IActionResult> CreateReader([FromBody] ReaderRequest request)
    {
        return ExecuteActionAsync(async () =>
        {
            var createdReader = await _readerService.AddReaderAsync(request.FullName, request.Email);
            return CreatedAtAction(
                nameof(GetReaderById),
                new { id = createdReader.Id },
                createdReader);
        });
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> UpdateReader(int id, [FromBody] ReaderRequest request)
    {
        return ExecuteActionAsync(async () =>
        {
            var updatedReader = await _readerService.UpdateReaderAsync(id, request.FullName, request.Email);
            return updatedReader is null
                ? NotFound(new { error = "Reader was not found." })
                : Ok(updatedReader);
        });
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> DeleteReader(int id)
    {
        return ExecuteActionAsync(async () =>
        {
            var deleted = await _readerService.DeleteReaderAsync(id);
            return deleted
                ? NoContent()
                : NotFound(new { error = "Reader was not found." });
        });
    }
}

public sealed record ReaderRequest(string FullName, string Email);
