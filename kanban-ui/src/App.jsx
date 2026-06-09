import { useEffect, useState } from "react";
import Column from "./components/Column";
import { getCards, createCard, moveCard, deleteCard } from "./services/api";

function App() {
  const [cards, setCards] = useState([]);
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [assignee, setAssignee] = useState("");

  useEffect(() => {
    async function loadCards() {
      const data = await getCards();
      setCards(data);
    }

    loadCards();
  }, []);

  async function handleCreateCard(e) {
    e.preventDefault();

    const newCard = {
      title,
      description,
      assignee
    };

    await createCard(newCard);

    const updatedCards = await getCards();
    setCards(updatedCards);

    setTitle("");
    setDescription("");
    setAssignee("");
  }

  async function handleMoveCard(id, column) {
    await moveCard(id, column);

    const updatedCards = await getCards();
    setCards(updatedCards);
  }

  async function handleDeleteCard(id) {
    await deleteCard(id);

    const updatedCards = await getCards();
    setCards(updatedCards);
  }

  const todoCards = cards.filter(card => card.column === 0);
  const inProgressCards = cards.filter(card => card.column === 1);
  const doneCards = cards.filter(card => card.column === 2);


  return (
    <div>
      <h1>Kanban Board</h1>

      <form onSubmit={handleCreateCard}>
        <input
          placeholder="Título"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
        />

        <input
          placeholder="Descrição"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
        />

        <input
          placeholder="Responsável"
          value={assignee}
          onChange={(e) => setAssignee(e.target.value)}
        />

        <button type="submit">
          Criar cartão
        </button>
      </form>

      <div className="board">
        <Column title="A Fazer" cards={todoCards} onMove={handleMoveCard} onDelete={handleDeleteCard}/>
        <Column title="Em Curso" cards={inProgressCards} onMove={handleMoveCard} onDelete={handleDeleteCard}/>
        <Column title="Concluído" cards={doneCards} onMove={handleMoveCard} onDelete={handleDeleteCard}/>
      </div>
    </div>
  );
}

export default App;