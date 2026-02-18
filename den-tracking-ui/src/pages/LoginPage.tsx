import { FormEvent, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { TextInput } from "../components/FormControls";
import { useAuth } from "../context/AuthContext";
import { useToast } from "../context/ToastContext";

export const LoginPage = () => {
  const navigate = useNavigate();
  const { login } = useAuth();
  const { error, success } = useToast();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [loading, setLoading] = useState(false);

  const onSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const message = await login(email, password);
      if (message) {
        error(message);
        return;
      }

      success("Login successful.");
      navigate("/dashboard");
    } catch {
      error("Login failed.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <main className="auth-layout">
      <form className="card auth-card" onSubmit={onSubmit}>
        <h2>Sign In</h2>
        <TextInput label="Email" value={email} onChange={setEmail} type="email" required />
        <TextInput label="Password" value={password} onChange={setPassword} type="password" required />
        <button type="submit" disabled={loading}>
          {loading ? "Signing in..." : "Login"}
        </button>
        <p className="muted">
          New account? <Link to="/register">Register</Link>
        </p>
      </form>
    </main>
  );
};
