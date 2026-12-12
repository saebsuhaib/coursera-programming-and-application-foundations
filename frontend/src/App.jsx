import { useState, useEffect } from 'react';
import './App.css';
import Login from './pages/Login';
import Register from './pages/Register';
import Dashboard from './pages/Dashboard';

// Main application component
function App() {
    const [page, setPage] = useState(window.location.hash);
    const [authenticated, setAuthenticated] = useState(false);
    const [loading, setLoading] = useState(true);

    // Check whether the user is logged in
    const checkAuth = async () => {
        setLoading(true);

        try {
            const response = await fetch('/api/auth/me');
            setAuthenticated(response.ok);
        } catch {
            setAuthenticated(false);
        } finally {
            setLoading(false);
        }
    };

    // Update the page when the URL changes
    useEffect(() => {
        const handleNavigation = () => {
            setPage(window.location.hash);
            checkAuth();
        };

        window.addEventListener('hashchange', handleNavigation);
        checkAuth();

        return () => {
            window.removeEventListener('hashchange', handleNavigation);
        };
    }, []);

    // Redirect unauthorized users to login
    useEffect(() => {
        if (!loading && !authenticated && page === '#dashboard') {
            window.location.hash = '#login';
        }
    }, [loading, authenticated, page]);

    // Wait for authentication check
    if (loading) {
        return (
            <div className="text-center mt-5">
                Loading...
            </div>
        );
    }

    // Protect the dashboard
    if (page === '#dashboard') {
        return authenticated ? <Dashboard /> : <Login />;
    }

    // Display the registration page
    if (page === '#register') {
        return <Register />;
    }

    return <Login />;
}

export default App;