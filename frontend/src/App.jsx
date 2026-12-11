import { useState, useEffect } from 'react';
import './App.css';
import Login from './pages/Login';
import Register from './pages/Register';
import Dashboard from './pages/Dashboard';

// Main application component
function App() {
    const [page, setPage] = useState(window.location.hash);

    // Update the page when the URL changes
    useEffect(() => {
        const handleNavigation = () => {
            setPage(window.location.hash);
        };

        window.addEventListener('hashchange', handleNavigation);

        return () => {
            window.removeEventListener('hashchange', handleNavigation);
        };
    }, []);

    // Display the registration or login page
    if (page === '#register') {
        return <Register />;
    }

    if (page === '#dashboard') {
        return <Dashboard />;
    }
    return <Login />;
}

export default App;