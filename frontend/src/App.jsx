import { useEffect, useState } from 'react';
import AuthForm from './components/AuthForm';
import { authService } from './services/authService';
import { todoService } from './services/todoService';

export default function App() {
  const [user, setUser] = useState(() => authService.getUser());
  const [todos, setTodos] = useState([]);
  const [newTitle, setNewTitle] = useState('');
  const [error, setError] = useState('');

  useEffect(() => {
    if (!user) return;

    const loadTodos = async () => {
      try {
        const data = await todoService.getAll();
        setTodos(data);
      } catch (err) {
        if (err.message === 'UNAUTHORIZED') {
          handleLogout();
        } else {
          setError(err.message);
        }
      }
    };

    loadTodos();
  }, [user]);

  const handleLogout = async () => {
    await authService.logout();
    setUser(null);
    setTodos([]);
  };

  const handleAddTodo = async (e) => {
    e.preventDefault();
    if (!newTitle.trim()) return;

    try {
      const created = await todoService.create(newTitle.trim());
      setTodos([created, ...todos]);
      setNewTitle('');
    } catch (err) {
      if (err.message === 'UNAUTHORIZED') handleLogout();
      else setError(err.message);
    }
  };

  const handleToggleTodo = async (todo) => {
    try {
      const updated = { ...todo, isCompleted: !todo.isCompleted };
      await todoService.update(todo.id, updated);
      setTodos(todos.map((t) => (t.id === todo.id ? updated : t)));
    } catch (err) {
      if (err.message === 'UNAUTHORIZED') handleLogout();
      else setError(err.message);
    }
  };

  const handleDeleteTodo = async (id) => {
    try {
      await todoService.delete(id);
      setTodos(todos.filter((t) => t.id !== id));
    } catch (err) {
      if (err.message === 'UNAUTHORIZED') handleLogout();
      else setError(err.message);
    }
  };

  // Show Login/Register screen if not authenticated
  if (!user) {
    return <AuthForm onAuthSuccess={(loggedInUser) => setUser(loggedInUser)} />;
  }

  return (
    <div style={{ maxWidth: '600px', margin: '2rem auto', padding: '1rem' }}>
      <header style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1.5rem' }}>
        <div>
          <h1 style={{ margin: 0 }}>My Todos</h1>
          <small>Welcome, {user.fullName || user.email}</small>
        </div>
        <button onClick={handleLogout} style={{ padding: '0.5rem 1rem', cursor: 'pointer' }}>
          Logout
        </button>
      </header>

      {error && <p style={{ color: 'red' }}>{error}</p>}

      <form onSubmit={handleAddTodo} style={{ display: 'flex', gap: '0.5rem', marginBottom: '1.5rem' }}>
        <input
          type="text"
          placeholder="Add a new task..."
          value={newTitle}
          onChange={(e) => setNewTitle(e.target.value)}
          style={{ flex: 1, padding: '0.6rem' }}
        />
        <button type="submit" style={{ padding: '0.6rem 1.2rem', cursor: 'pointer' }}>
          Add
        </button>
      </form>

      <ul style={{ listStyle: 'none', padding: 0 }}>
        {todos.map((todo) => (
          <li
            key={todo.id}
            style={{
              display: 'flex',
              justifyContent: 'space-between',
              alignItems: 'center',
              padding: '0.75rem',
              borderBottom: '1px solid #eee',
            }}
          >
            <span
              onClick={() => handleToggleTodo(todo)}
              style={{
                textDecoration: todo.isCompleted ? 'line-through' : 'none',
                cursor: 'pointer',
                flex: 1,
              }}
            >
              {todo.title}
            </span>
            <button onClick={() => handleDeleteTodo(todo.id)} style={{ color: 'red', cursor: 'pointer' }}>
              Delete
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}
