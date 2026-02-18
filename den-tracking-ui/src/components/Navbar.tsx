import { Link, NavLink } from "react-router-dom";
import { useAuth } from "../context/AuthContext";

export const Navbar = () => {
  const { isAuthenticated, logout, user } = useAuth();

  if (!isAuthenticated) {
    return null;
  }

  return (
    <header className="navbar">
      <Link to="/dashboard" className="brand">
        DenTracking
      </Link>
      <nav>
        <NavLink to="/dashboard">Dashboard</NavLink>
        <NavLink to="/dental-health">Dental Health</NavLink>
        <NavLink to="/profile">Profile</NavLink>
      </nav>
      <div className="navbar-actions">
        <span>{user?.fullName}</span>
        <button type="button" onClick={logout}>
          Logout
        </button>
      </div>
    </header>
  );
};
