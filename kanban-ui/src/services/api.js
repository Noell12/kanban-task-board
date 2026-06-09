const API_URL = "https://localhost:7128/api/cards";

const authHeader = {
  Authorization: "Basic " + btoa("admin:1234"),
  "Content-Type": "application/json"
};

export async function getCards() {
  const response = await fetch(API_URL, {
    headers: authHeader
  });

  return await response.json();
}

export async function createCard(card) {
  const response = await fetch(API_URL, {
    method: "POST",
    headers: authHeader,
    body: JSON.stringify(card),
  });
  return await response.json();
}

export async function moveCard(id, column) {
  const response = await fetch(`${API_URL}/${id}/move`, {
    method: "PATCH",
    headers: authHeader,
    body: JSON.stringify({ column }),
  });

  return await response.json();
}

export async function deleteCard(id) {
  await fetch(`${API_URL}/${id}`, {
    method: "DELETE",
    headers: authHeader,
  });
}