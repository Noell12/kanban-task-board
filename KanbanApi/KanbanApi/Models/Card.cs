using System.Globalization;

namespace KanbanApi.Models
{
    public enum CardColumn
    {
        AFazer,
        EmCurso,
        Concluido
    }

    public class Card
    {
        public Guid Id { get; set; } = Guid.NewGuid(); //cria um id único universal, gerado pela aplicação (não depende de uma DB)
        public string Title { get; set; } = string.Empty;
        public string Description {  get; set; } = string.Empty;
        public CardColumn Column { get; set; } = CardColumn.AFazer;
        public string Assignee { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; //Utc para garantir que está em Tempo Universal Coordenado
        

    }
}
