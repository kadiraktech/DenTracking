import axios from "axios";

let getToken: (() => string | null) | null = null;

export const setTokenProvider = (provider: () => string | null) => {
  getToken = provider;
};

export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? "https://localhost:7091"
});

apiClient.interceptors.request.use((config) => {
  const token = getToken?.();
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});
