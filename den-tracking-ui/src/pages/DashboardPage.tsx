import { useEffect, useState } from "react";
import { api } from "../api";
import { Card } from "../components/Card";
import { DataTable } from "../components/DataTable";
import type { DentalSummary } from "../api/types";
import { useToast } from "../context/ToastContext";

export const DashboardPage = () => {
  const [summary, setSummary] = useState<DentalSummary | null>(null);
  const { error } = useToast();

  useEffect(() => {
    api.getSummary().then(setSummary).catch(() => error("Dashboard could not be loaded."));
  }, [error]);

  return (
    <main className="page">
      <Card title="7-Day Summary">
        <DataTable
          columns={["Goal", "Date", "Time", "Duration", "Applied"]}
          rows={(summary?.last7DaysEntries ?? []).map((entry) => [
            entry.goalTitle,
            entry.entryDate,
            entry.entryTime,
            `${entry.durationMinutes} min`,
            entry.applied ? "Yes" : "No"
          ])}
        />
      </Card>
      <Card title="Daily Recommendation">
        {summary?.dailyRecommendation ? (
          <>
            <h4>{summary.dailyRecommendation.title}</h4>
            <p>{summary.dailyRecommendation.text}</p>
          </>
        ) : (
          <p className="muted">No active recommendation found.</p>
        )}
      </Card>
    </main>
  );
};
