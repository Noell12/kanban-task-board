using KanbanApi.DTOs;
using KanbanApi.Models;

namespace KanbanApi.Services
{
    public class CardService
    {
        private readonly List<Card> _cards = new(); //vai guardar os cartões, readonly -> para não apontar para outra lista (mas os itens podem ser alterados)

        public List<Card> GetAll()
        {
            return _cards;
        }

        public Card Create(CreateCardDto dto)
        {
            var card = new Card()
            {
                Title = dto.Title,
                Description = dto.Description,
                Assignee = dto.Assignee
            };

            _cards.Add(card);

            return card;
        }

        public Card? Update(Guid id, UpdateCardDto dto)
        {
            var card = _cards.FirstOrDefault(c => c.Id == id); //procura o card

            if(card == null)
                return null;

            card.Title = dto.Title;                  //atualiza os campos
            card.Description = dto.Description;
            card.Assignee = dto.Assignee;

            return card;
        }

        public Card? Move(Guid id, CardColumn newcolumn)
        {
            var card = _cards.FirstOrDefault(c => c.Id == id);

            if (card == null)
                return null;

            card.Column = newcolumn;    //altera a coluna do cartão

            return card;
        }

        public bool Delete(Guid id)
        {
            var card = _cards.FirstOrDefault(c => c.Id == id);

            if (card == null)
                return false;

            _cards.Remove(card);  //remove da lista

            return true;
        }

    }
}
