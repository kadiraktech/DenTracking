export interface AuthResponse {
  success: boolean;
  message: string;
  accessToken?: string;
  expiresAtUtc?: string;
  userId?: number;
  email?: string;
  fullName?: string;
}

export interface ApiResult {
  success: boolean;
  message: string;
}

export interface Goal {
  id: number;
  title: string;
  description?: string;
  period: string;
  importance: number;
  createdAt: string;
}

export interface EntrySummary {
  goalId: number;
  goalTitle: string;
  entryDate: string;
  entryTime: string;
  durationMinutes: number;
  applied: boolean;
}

export interface Recommendation {
  id: number;
  title: string;
  text: string;
}

export interface Note {
  id: number;
  text: string;
  imagePath?: string;
  createdAt: string;
}

export interface DentalSummary {
  fullName: string;
  last7DaysEntries: EntrySummary[];
  dailyRecommendation: Recommendation | null;
}

export interface Profile {
  userId: number;
  email: string;
  fullName: string;
  birthDate: string;
}
