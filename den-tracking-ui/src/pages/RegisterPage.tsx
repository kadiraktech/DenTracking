import { FormEvent, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { TextInput } from "../components/FormControls";
import { useAuth } from "../context/AuthContext";
import { useToast } from "../context/ToastContext";

export const RegisterPage = () => {
  const navigate = useNavigate();
  const { register } = useAuth();
  const { success, error } = useToast();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [fullName, setFullName] = useState("");
  const [birthDate, setBirthDate] = useState("2000-01-01");
  const [loading, setLoading] = useState(false);

  const onSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const message = await register({ email, password, fullName, birthDate });
      if (message) {
        error(message);
        return;
      }

      success("Registration complete. Please login.");
      navigate("/login");
    } catch {
      error("Registration failed.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <main className="auth-layout">
      <form className="card auth-card" onSubmit={onSubmit}>
        <h2>Create Account</h2>
        <TextInput label="Full Name" value={fullName} onChange={setFullName} required />
        <TextInput label="Email" value={email} onChange={setEmail} type="email" required />
        <TextInput label="Password" value={password} onChange={setPassword} type="password" required />
        <TextInput label="Birth Date" value={birthDate} onChange={setBirthDate} type="date" required />
        <button type="submit" disabled={loading}>
          {loading ? "Submitting..." : "Register"}
        </button>
        <p className="muted">
          Already registered? <Link to="/login">Login</Link>
        </p>
      </form>
    </main>
  );
};
