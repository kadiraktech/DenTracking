import { apiClient } from "./client";
import type { ApiResult, AuthResponse, DentalSummary, EntrySummary, Goal, Note, Profile } from "./types";

export const api = {
  register: async (payload: { email: string; password: string; fullName: string; birthDate: string }) =>
    (await apiClient.post<AuthResponse>("/api/auth/register", payload)).data,

  login: async (payload: { email: string; password: string }) =>
    (await apiClient.post<AuthResponse>("/api/auth/login", payload)).data,

  getProfile: async () => (await apiClient.get<Profile>("/api/profile")).data,

  updateProfile: async (payload: { email: string; fullName: string; birthDate: string; newPassword?: string }) =>
    (await apiClient.put<ApiResult>("/api/profile", payload)).data,

  getSummary: async () => (await apiClient.get<DentalSummary>("/api/dental/summary")).data,

  getGoals: async () => (await apiClient.get<Goal[]>("/api/dental/goals")).data,

  createGoal: async (payload: { title: string; description?: string; period: string; importance: number }) =>
    (await apiClient.post<ApiResult>("/api/dental/goals", payload)).data,

  deleteGoal: async (goalId: number, confirmed = false) =>
    (await apiClient.delete<ApiResult>(`/api/dental/goals/${goalId}?confirmed=${confirmed}`)).data,

  addStatus: async (payload: {
    goalId: number;
    entryDate: string;
    entryTime: string;
    durationMinutes: number;
    applied: boolean;
  }) => (await apiClient.post<ApiResult>("/api/dental/status", payload)).data,

  getLast7Days: async () => (await apiClient.get<EntrySummary[]>("/api/dental/status/7days")).data,

  getNotes: async () => (await apiClient.get<Note[]>("/api/notes")).data,

  addNote: async (payload: { text: string; image?: File | null }) => {
    const form = new FormData();
    form.append("text", payload.text);
    if (payload.image) {
      form.append("image", payload.image);
    }

    return (await apiClient.post<ApiResult>("/api/notes", form)).data;
  }
};
