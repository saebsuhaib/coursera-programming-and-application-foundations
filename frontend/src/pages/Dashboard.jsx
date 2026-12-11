// Notes dashboard component
function Dashboard() {
    return (
        <div>
            {/* Navigation bar */}
            <nav className="navbar bg-white border-bottom px-4">
                <span className="navbar-brand">MyNotesApp</span>

                <a href="#login" className="btn btn-outline-secondary">
                    Logout
                </a>
            </nav>

            {/* Main notes section */}
            <div className="container mt-4">
                <div className="d-flex justify-content-between align-items-center mb-4">
                    <h2>My Notes</h2>

                    <button className="btn btn-primary">
                        + Add Note
                    </button>
                </div>

                {/* Example note */}
                <div className="row">
                    <div className="col-md-4 mb-3">
                        <div className="card shadow-sm">
                            <div className="card-body">
                                <h5 className="card-title">Grocery List</h5>
                                <p className="card-text">
                                    Milk, eggs, and bread.
                                </p>

                                <button className="btn btn-outline-primary btn-sm me-2">
                                    Edit
                                </button>

                                <button className="btn btn-outline-danger btn-sm">
                                    Delete
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}

export default Dashboard;