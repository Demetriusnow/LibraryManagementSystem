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
    public async Task<IActionResult> UpdateReader(int id, [FromBody] ReaderRequest request)
    {
        if (await _readerService.GetReaderByIdAsync(id) is null)
        {
            return NotFound(new { error = "Reader was not found." });
        }

        return await ExecuteActionAsync(async () =>
        {
            var updatedReader = await _readerService.UpdateReaderAsync(id, request.FullName, request.Email);
            return Ok(updatedReader);
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteReader(int id)
    {
        if (await _readerService.GetReaderByIdAsync(id) is null)
        {
            return NotFound(new { error = "Reader was not found." });
        }

        return await ExecuteActionAsync(async () =>
        {
            await _readerService.DeleteReaderAsync(id);
            return NoContent();
        });
    }
}

public sealed record ReaderRequest(string FullName, string Email);
