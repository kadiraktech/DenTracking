import { FormEvent, useEffect, useMemo, useState } from "react";
import { api } from "../api";
import type { EntrySummary, Goal, Note } from "../api/types";
import { Card } from "../components/Card";
import { DataTable } from "../components/DataTable";
import { SelectInput, TextAreaInput, TextInput } from "../components/FormControls";
import { Tabs } from "../components/Tabs";
import { useToast } from "../context/ToastContext";

export const DentalHealthPage = () => {
  const [activeTab, setActiveTab] = useState("goals");
  const [goals, setGoals] = useState<Goal[]>([]);
  const [entries, setEntries] = useState<EntrySummary[]>([]);
  const [notes, setNotes] = useState<Note[]>([]);

  const [goalForm, setGoalForm] = useState({ title: "", description: "", period: "Daily", importance: "2" });
  const [statusForm, setStatusForm] = useState({ goalId: "", entryDate: new Date().toISOString().slice(0, 10), entryTime: "08:00", durationMinutes: "2", applied: true });
  const [noteText, setNoteText] = useState("");
  const [noteImage, setNoteImage] = useState<File | null>(null);

  const { success, error } = useToast();

  const loadData = async () => {
    try {
      const [goalData, entryData, noteData] = await Promise.all([api.getGoals(), api.getLast7Days(), api.getNotes()]);
      setGoals(goalData);
      setEntries(entryData);
      setNotes(noteData);
      if (!statusForm.goalId && goalData.length > 0) {
        setStatusForm((prev) => ({ ...prev, goalId: String(goalData[0].id) }));
      }
    } catch {
      error("Dental health data could not be loaded.");
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const goalOptions = useMemo(() => goals.map((goal) => ({ value: String(goal.id), label: goal.title })), [goals]);

  const onGoalSubmit = async (e: FormEvent) => {
    e.preventDefault();
    try {
      const response = await api.createGoal({
        title: goalForm.title,
        description: goalForm.description || undefined,
        period: goalForm.period,
        importance: Number(goalForm.importance)
      });
      if (!response.success) {
        error(response.message);
        return;
      }

      success("Goal created.");
      setGoalForm({ title: "", description: "", period: "Daily", importance: "2" });
      await loadData();
    } catch {
      error("Goal could not be created.");
    }
  };

  const onStatusSubmit = async (e: FormEvent) => {
    e.preventDefault();
    if (!statusForm.goalId) {
      error("Select a goal first.");
      return;
    }

    try {
      const response = await api.addStatus({
        goalId: Number(statusForm.goalId),
        entryDate: statusForm.entryDate,
        entryTime: `${statusForm.entryTime}:00`,
        durationMinutes: Number(statusForm.durationMinutes),
        applied: statusForm.applied
      });
      if (!response.success) {
        error(response.message);
        return;
      }

      success("Status saved.");
      await loadData();
    } catch {
      error("Status could not be created.");
    }
  };

  const onNoteSubmit = async (e: FormEvent) => {
    e.preventDefault();
    try {
      const response = await api.addNote({ text: noteText, image: noteImage });
      if (!response.success) {
        error(response.message);
        return;
      }

      success("Note added.");
      setNoteText("");
      setNoteImage(null);
      await loadData();
    } catch {
      error("Note could not be created.");
    }
  };

  const onDeleteGoal = async (id: number) => {
    try {
      const response = await api.deleteGoal(id, true);
      if (!response.success) {
        error(response.message);
        return;
      }
      success("Goal deleted.");
      await loadData();
    } catch {
      error("Goal deletion failed.");
    }
  };

  return (
    <main className="page">
      <Tabs
        active={activeTab}
        tabs={[
          { key: "goals", label: "Goals" },
          { key: "status", label: "Status" },
          { key: "notes", label: "Notes" }
        ]}
        onChange={setActiveTab}
      />

      {activeTab === "goals" && (
        <Card title="Goals">
          <form onSubmit={onGoalSubmit} className="form-grid">
            <TextInput label="Title" value={goalForm.title} onChange={(v) => setGoalForm({ ...goalForm, title: v })} required />
            <TextInput label="Period" value={goalForm.period} onChange={(v) => setGoalForm({ ...goalForm, period: v })} required />
            <SelectInput
              label="Importance"
              value={goalForm.importance}
              options={[
                { value: "0", label: "Low" },
                { value: "1", label: "Medium" },
                { value: "2", label: "High" }
              ]}
              onChange={(v) => setGoalForm({ ...goalForm, importance: v })}
            />
            <TextAreaInput label="Description" value={goalForm.description} onChange={(v) => setGoalForm({ ...goalForm, description: v })} />
            <button type="submit">Add Goal</button>
          </form>

          <DataTable
            columns={["Title", "Period", "Importance", "Actions"]}
            rows={goals.map((goal) => [
              goal.title,
              goal.period,
              String(goal.importance),
              <button type="button" key={goal.id} onClick={() => onDeleteGoal(goal.id)}>
                Delete
              </button>
            ])}
          />
        </Card>
      )}

      {activeTab === "status" && (
        <Card title="Status Entries">
          <form onSubmit={onStatusSubmit} className="form-grid">
            <SelectInput label="Goal" value={statusForm.goalId} options={goalOptions} onChange={(v) => setStatusForm({ ...statusForm, goalId: v })} />
            <TextInput label="Date" value={statusForm.entryDate} onChange={(v) => setStatusForm({ ...statusForm, entryDate: v })} type="date" required />
            <TextInput label="Time" value={statusForm.entryTime} onChange={(v) => setStatusForm({ ...statusForm, entryTime: v })} type="time" required />
            <TextInput
              label="Duration (minutes)"
              value={statusForm.durationMinutes}
              onChange={(v) => setStatusForm({ ...statusForm, durationMinutes: v })}
              type="number"
              required
            />
            <label className="field checkbox-field">
              <input
                type="checkbox"
                checked={statusForm.applied}
                onChange={(e) => setStatusForm({ ...statusForm, applied: e.target.checked })}
              />
              <span>Applied</span>
            </label>
            <button type="submit">Add Status</button>
          </form>

          <DataTable
            columns={["Goal", "Date", "Time", "Duration", "Applied"]}
            rows={entries.map((entry) => [
              entry.goalTitle,
              entry.entryDate,
              entry.entryTime,
              `${entry.durationMinutes} min`,
              entry.applied ? "Yes" : "No"
            ])}
          />
        </Card>
      )}

      {activeTab === "notes" && (
        <Card title="Notes">
          <form onSubmit={onNoteSubmit} className="form-grid">
            <TextAreaInput label="Text" value={noteText} onChange={setNoteText} required />
            <label className="field">
              <span>Image (optional)</span>
              <input type="file" accept=".png,.jpg,.jpeg" onChange={(e) => setNoteImage(e.target.files?.[0] ?? null)} />
            </label>
            <button type="submit">Add Note</button>
          </form>

          <DataTable
            columns={["Text", "Image", "Created"]}
            rows={notes.map((note) => [
              note.text,
              note.imagePath ? (
                <a key={note.id} href={`${import.meta.env.VITE_API_BASE_URL ?? "https://localhost:7091"}${note.imagePath}`} target="_blank" rel="noreferrer">
                  View image
                </a>
              ) : (
                "-"
              ),
              new Date(note.createdAt).toLocaleString()
            ])}
          />
        </Card>
      )}
    </main>
  );
};
