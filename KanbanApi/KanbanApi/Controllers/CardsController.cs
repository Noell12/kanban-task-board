using KanbanApi.Services;
using Microsoft.AspNetCore.Mvc;
using KanbanApi.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace KanbanApi.Controllers;

[Authorize]      //protege todos os endpoints
[ApiController]
[Route("api/[controller]")]    //api/cards
public class CardsController : ControllerBase
{
    private readonly CardService _cardService;

    public CardsController(CardService cardService)
    {
        _cardService = cardService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var cards = _cardService.GetAll();

        return Ok(cards);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateCardDto dto)
    {
        var createdCard = _cardService.Create(dto);

        return Ok(createdCard);
    }

    [HttpPut("{id}")]   //PUT /api/cards/{id}
    public IActionResult Update(Guid id, [FromBody] UpdateCardDto dto)
    {
        var updatedCard = _cardService.Update(id, dto);

        if (updatedCard == null)
            return NotFound();

        return Ok(updatedCard);
    }

    [HttpPatch("{id}/move")]    //PATCH /api/cards/{id}/move
    public IActionResult Move(Guid id, [FromBody] MoveCardDto dto)
    {
        var updatedCard = _cardService.Move(id, dto.column);

        if (updatedCard == null)
            return NotFound();

        return Ok(updatedCard);
    }

    [HttpDelete("{id}")]    //DELETE api/cards/{id}
    public IActionResult Delete(Guid id)
    {
        var success = _cardService.Delete(id);

        if(success == false)
            return NotFound();

        return NoContent();
    }

}



