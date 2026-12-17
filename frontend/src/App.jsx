import { useState, useEffect } from "react";
import { getTodos, createTodo, updateTodo, deleteTodo } from "./services/todoApi";
import "./App.css";

function App() {
  const [todos, setTodos] = useState([]);
  const [newTitle, setNewTitle] = useState("");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    loadTodos();
  }, []);

  const loadTodos = async () => {
    try {
      setLoading(true);
      const data = await getTodos();
      setTodos(data);
      setError("");
    } catch (err) {
      setError("Could not connect to the .NET API. Make sure backend is running.");
    } finally {
      setLoading(false);
    }
  };

  const handleAdd = async (e) => {
    e.preventDefault();
    if (!newTitle.trim()) return;

    try {
      const created = await createTodo(newTitle);
      setTodos([created, ...todos]);
      setNewTitle("");
      setError("");
    } catch (err) {
      setError(err.message);
    }
  };

  const handleToggle = async (todo) => {
    try {
      const updated = await updateTodo(todo.id, todo.title, !todo.isCompleted);
      setTodos(todos.map((t) => (t.id === todo.id ? updated : t)));
    } catch (err) {
      setError(err.message);
    }
  };

  const handleDelete = async (id) => {
    try {
      await deleteTodo(id);
      setTodos(todos.filter((t) => t.id !== id));
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <div className="container">
      <h1>Full-Stack Todo App</h1>
      <p className="subtitle">.NET 11 + PostgreSQL + React</p>

      {error && <div className="error-banner">{error}</div>}

      <form onSubmit={handleAdd} className="todo-form">
        <input
          type="text"
          placeholder="What needs to be done?"
          value={newTitle}
          onChange={(e) => setNewTitle(e.target.value)}
        />
        <button type="submit">Add</button>
      </form>

      {loading ? (
        <p>Loading tasks...</p>
      ) : todos.length === 0 ? (
        <p className="empty-text">No tasks yet. Add one above!</p>
      ) : (
        <ul className="todo-list">
          {todos.map((todo) => (
            <li key={todo.id} className={todo.isCompleted ? "completed" : ""}>
              <span onClick={() => handleToggle(todo)} className="todo-title">
                {todo.isCompleted ? "✅ " : "⬜ "}
                {todo.title}
              </span>
              <button onClick={() => handleDelete(todo.id)} className="delete-btn">
                Delete
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

export default App;
