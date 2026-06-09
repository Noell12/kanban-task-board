import Card from "./Card";

function Column({ title, cards, onMove, onDelete }) {
  return (
    <div className="column">
      <h2>{title}</h2>

      {cards.map(card => (
        <Card
          key={card.id}
          card={card}
          onMove={onMove}
          onDelete={onDelete}
        />
      ))}
    </div>
  );
}


export default Column;