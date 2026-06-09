function Card({ card, onMove, onDelete }) {
  return (
    <div className="card">
      <strong>{card.title}</strong>
      <p>{card.description}</p>
      <small>{card.assignee}</small>

      <div className="card-actions">
        {card.column !== 0 && (
          <button onClick={() => onMove(card.id, 0)}>A Fazer</button>
        )}

        {card.column !== 1 && (
          <button onClick={() => onMove(card.id, 1)}>Em Curso</button>
        )}

        {card.column !== 2 && (
          <button onClick={() => onMove(card.id, 2)}> Concluído</button>
        )}

        <button
          onClick={() => onDelete(card.id)}
          style={{ color: "red" }}
        >
          🗑 Delete
        </button>
      </div>
    </div>
  );
}

export default Card;