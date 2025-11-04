using FCG.Application.DTOs.Promotions;
using FCG.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PromotionsController : ControllerBase
{
    private readonly PromotionService _promotionService;

    public PromotionsController(PromotionService promotionService)
    {
        _promotionService = promotionService;
    }

    /// <summary>
    /// Creates a new promotion for a game. (Admin Only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")] 
    [ProducesResponseType(typeof(PromotionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PromotionDto>> CreatePromotion(
        [FromBody] CreatePromotionDto dto,
        CancellationToken cancellationToken)
    {
  
        var result = await _promotionService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(CreatePromotion), result);
    }
}
