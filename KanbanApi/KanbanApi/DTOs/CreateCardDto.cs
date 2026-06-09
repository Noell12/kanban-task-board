using System.Globalization;

namespace KanbanApi.DTOs;

//criei o DTO porque o cliente(React) não deve enviar o id, createdAt e column, estes dados são responsabilidade do backend

public class CreateCardDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Assignee { get; set; } = string.Empty;
}
