import { FormEvent, useEffect, useState } from "react";
import { api } from "../api";
import { Card } from "../components/Card";
import { TextInput } from "../components/FormControls";
import type { Profile } from "../api/types";
import { useToast } from "../context/ToastContext";

export const ProfilePage = () => {
  const [profile, setProfile] = useState<Profile | null>(null);
  const [newPassword, setNewPassword] = useState("");
  const { success, error } = useToast();

  useEffect(() => {
    api.getProfile().then(setProfile).catch(() => error("Profile could not be loaded."));
  }, [error]);

  const onSubmit = async (e: FormEvent) => {
    e.preventDefault();
    if (!profile) {
      return;
    }

    try {
      const response = await api.updateProfile({ ...profile, newPassword: newPassword || undefined });
      if (!response.success) {
        error(response.message);
        return;
      }

      setNewPassword("");
      success("Profile updated.");
    } catch {
      error("Profile update failed.");
    }
  };

  if (!profile) {
    return <main className="page"><p>Loading...</p></main>;
  }

  return (
    <main className="page">
      <Card title="Profile">
        <form onSubmit={onSubmit} className="form-grid">
          <TextInput label="Full Name" value={profile.fullName} onChange={(v) => setProfile({ ...profile, fullName: v })} required />
          <TextInput label="Email" value={profile.email} onChange={(v) => setProfile({ ...profile, email: v })} type="email" required />
          <TextInput label="Birth Date" value={profile.birthDate} onChange={(v) => setProfile({ ...profile, birthDate: v })} type="date" required />
          <TextInput label="New Password" value={newPassword} onChange={setNewPassword} type="password" />
          <button type="submit">Save Changes</button>
        </form>
      </Card>
    </main>
  );
};
