import { useState, useEffect } from "react";
import Login from "./pages/Login.jsx";
import Dashboard from "./pages/Dashboard.jsx";

export default function App() {
  const [token, setToken] = useState(null);
  const [role, setRole] = useState(null);

  // Ielasa auth tikai vienreiz, kad lapa ielādējas
  useEffect(() => {
    const t = localStorage.getItem("token");
    const r = localStorage.getItem("role");
    if (t) {
      setToken(t);
      setRole(r);
    }
  }, []);

  function handleLogin(data) {
    localStorage.setItem("token", data.token);
    localStorage.setItem("role", data.role);

    setToken(data.token);
    setRole(data.role);
  }

  function handleLogout() {
    localStorage.removeItem("token");
    localStorage.removeItem("role");

    setToken(null);
    setRole(null);
  }

  if (!token) {
    return <Login onLogin={handleLogin} />;
  }

  return <Dashboard role={role} onLogout={handleLogout} />;
}