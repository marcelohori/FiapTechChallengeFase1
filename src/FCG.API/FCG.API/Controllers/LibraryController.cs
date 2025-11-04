using FCG.Application.DTOs.Library;
using FCG.Application.Services;
using FCG.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic; // <--- Adicionado para a correção
using System.Threading; // <-- Adicionado para CancellationToken (implícito)
using System.Threading.Tasks; // <-- Adicionado para Task (implícito)

namespace FCG.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LibraryController : ControllerBase
{
    private readonly LibraryService _libraryService;
    private readonly ICurrentUserService _currentUserService;

    public LibraryController(LibraryService libraryService, ICurrentUserService currentUserService)
    {
        _libraryService = libraryService;
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Get the current user's library
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserGameDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserGameDto>>> GetLibrary(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
            return Unauthorized();

        var library = await _libraryService.GetUserLibraryAsync(userId.Value, cancellationToken);
        return Ok(library);
    }

    /// <summary>
    /// Add a game to the current user's library
    /// </summary>
    [HttpPost("{gameId:guid}")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddGame(Guid gameId, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
            return Unauthorized();

        try
        {
            await _libraryService.AddGameToLibraryAsync(userId.Value, gameId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        // --- CORREÇÃO AQUI ---
        // Especificamos qual KeyNotFoundException queremos apanhar.
        catch (System.Collections.Generic.KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Remove a game from the current user's library
    /// </summary>
    [HttpDelete("{gameId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveGame(Guid gameId, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
            return Unauthorized();

        try
        {
            await _libraryService.RemoveGameFromLibraryAsync(userId.Value, gameId, cancellationToken);
            return NoContent();
        }
        // --- CORREÇÃO AQUI ---
        // Especificamos qual KeyNotFoundException queremos apanhar.
        catch (System.Collections.Generic.KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
    }
}
