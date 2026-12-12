import { useState, useEffect } from 'react';

// Notes dashboard component
function Dashboard() {
    const [notes, setNotes] = useState([]);
    const [error, setError] = useState('');
    const [showForm, setShowForm] = useState(false);
    const [title, setTitle] = useState('');
    const [content, setContent] = useState('');
    const [editingId, setEditingId] = useState(null);

    // Retrieve notes from the backend
    const fetchNotes = async () => {
        try {
            const response = await fetch('/api/notes');

            if (!response.ok) {
                throw new Error('Unable to retrieve notes');
            }

            const data = await response.json();
            setNotes(data);
            setError('');
        } catch {
            setError('Unable to load notes.');
        }
    };
    // Open the form with the existing note
    const editNote = (note) => {
        setEditingId(note.id);
        setTitle(note.title);
        setContent(note.content);
        setShowForm(true);
    };
    // Create a new note
    const createNote = async (e) => {
        e.preventDefault();

        try {
            const response = await fetch(
                editingId !== null ? `/api/notes/${editingId}` : '/api/notes', {
                method: editingId !== null ? 'PUT' : 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'X-CSRF-Protection': '1'
                },
                body: JSON.stringify({ title, content })
            });

            if (!response.ok) {
                throw new Error('Unable to create note');
            }

        // Clear and close the form
        setTitle('');
        setContent('');
        setShowForm(false);
        setEditingId(null);

        // Refresh the notes
        await fetchNotes();
    } catch {
        setError('Unable to create note.');
    }
};
// Delete an existing note
const deleteNote = async (id) => {
    if (!window.confirm('Are you sure you want to delete this note?')) {
        return;
    }

    try {
        const response = await fetch(`/api/notes/${id}`, {
            method: 'DELETE',
            headers: {
                'X-CSRF-Protection': '1'
            }
        });

        if (!response.ok) {
            throw new Error('Unable to delete note');
        }

        // Close the form if the deleted note was being edited
        if (editingId === id) {
            setEditingId(null);
            setShowForm(false);
            setTitle('');
            setContent('');
        }

        // Refresh the notes
        await fetchNotes();
    } catch {
        setError('Unable to delete note.');
    }
};
    // Log out the current user
    const handleLogout = async () => {
        try {
            const response = await fetch('/api/auth/logout', {
                method: 'POST',
                headers: {
                    'X-CSRF-Protection': '1'
                }
            });

            if (!response.ok) {
                throw new Error('Unable to log out');
            }

            window.location.hash = '#login';
        } catch {
            setError('Unable to log out.');
        }
    };
    // Load notes when the dashboard opens
    useEffect(() => {
        fetchNotes();
    }, []);

    return (
        <div>
            {/* Navigation bar */}
            <nav className="navbar bg-white border-bottom px-4">
                <span className="navbar-brand">MyNotesApp</span>

                <button
                    className="btn btn-outline-secondary"
                    onClick={handleLogout}
                >
                    Logout
                </button>
            </nav>

            {/* Main notes section */}
            <div className="container mt-4">
                <div className="d-flex justify-content-between align-items-center mb-4">
                    <h2>My Notes</h2>

                    <button
                        className="btn btn-primary"
                        onClick={() => {
                            setEditingId(null);
                            setTitle('');
                            setContent('');
                            setShowForm(true);
                        }}
                    >
                        + Add Note
                    </button>
                </div>
                {/* Add note form */}
                {showForm && (
                    <div className="card shadow-sm p-3 mb-4">
                        <h4>{editingId !== null ? 'Edit Note' : 'Add Note'}</h4>

                        <form onSubmit={createNote}>
                            <div className="mb-3">
                                <label className="form-label">Title</label>
                                <input
                                type="text"
                                className="form-control"
                                value={title}
                                onChange={(e) => setTitle(e.target.value)}
                                required
                                />
                            </div>

                            <div className="mb-3">
                                <label className="form-label">Content</label>
                                <textarea
                                    className="form-control"
                                    rows="4"
                                    value={content}
                                    onChange={(e) => setContent(e.target.value)}
                                    required
                                />
                            </div>

                            <button type="submit" className="btn btn-primary me-2">
                                Save Note
                            </button>

                            <button
                                type="button"
                                className="btn btn-secondary"
                                onClick={() => {
                                    setShowForm(false);
                                    setTitle('');
                                    setContent('');
                                    setEditingId(null);
                                }}
                            >
                                Cancel
                            </button>
                        </form>
                    </div>
                )}
                {error && (
                    <div className="alert alert-danger">{error}</div>
                )}

                {/* Display a message if there are no notes */}
                {!error && notes.length === 0 && (
                    <p className="text-muted">
                        No notes yet. Create your first note!
                    </p>
                )}

                {/* Display saved notes */}
                <div className="row">
                    {notes.map((note) => (
                        <div className="col-md-4 mb-3" key={note.id}>
                            <div className="card shadow-sm">
                                <div className="card-body">
                                    <h5 className="card-title">
                                        {note.title}
                                    </h5>

                                    <p className="card-text">
                                        {note.content}
                                    </p>

                                    <button
                                        className="btn btn-outline-primary btn-sm me-2"
                                        onClick={() => editNote(note)}
                                    >
                                        Edit
                                    </button>

                                    <button
                                        className="btn btn-outline-danger btn-sm"
                                        onClick={() => deleteNote(note.id)}
                                    >

                                        Delete
                                    </button>
                                </div>
                            </div>
                        </div>
                    ))}
                </div>
            </div>
        </div>
    );
}

export default Dashboard;