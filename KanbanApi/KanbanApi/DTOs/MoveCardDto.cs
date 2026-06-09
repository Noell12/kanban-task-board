using KanbanApi.Models;

namespace KanbanApi.DTOs;

public class MoveCardDto
{
    public CardColumn column { get; set; }  //só queremos alterar a coluna
}
