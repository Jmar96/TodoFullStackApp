const API_URL = import.meta.env.VITE_API_URL;

export const getTodos = async () => {
  const response = await fetch(API_URL);
  if (!response.ok) throw new Error("Failed to fetch todos.");
  return response.json();
};

export const createTodo = async (title) => {
  const response = await fetch(API_URL, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ title }),
  });
  if (!response.ok) throw new Error("Failed to create todo.");
  return response.json();
};

export const updateTodo = async (id, title, isCompleted) => {
  const response = await fetch(`${API_URL}/${id}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ title, isCompleted }),
  });
  if (!response.ok) throw new Error("Failed to update todo.");
  return response.json();
};

export const deleteTodo = async (id) => {
  const response = await fetch(`${API_URL}/${id}`, {
    method: "DELETE",
  });
  if (!response.ok) throw new Error("Failed to delete todo.");
};
