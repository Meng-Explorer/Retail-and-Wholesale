import { defineStore } from "pinia";
import axios from "axios";
import router from "../router";

const api = axios.create({
  baseURL: "/api",
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response && error.response.status === 401) {
      localStorage.removeItem("token");
      router.push("/login");
    }
    return Promise.reject(error);
  },
);

export const useAppStore = defineStore("app", {
  state: () => ({
    token: localStorage.getItem("token") || null,
    stores: [],
    customers: [],
    items: [],
  }),
  getters: {
    isAuthenticated: (state) => !!state.token,
  },
  actions: {
    async login(username, password) {
      try {
        const res = await api.post("/Auth/login", { username, password });
        this.token = res.data.data.token;
        localStorage.setItem("token", this.token);
        router.push("/dashboard");
        return true;
      } catch (error) {
        console.error("Login failed", error);
        return false;
      }
    },
    async logout() {
      try {
        await api.post("/Auth/logout");
      } finally {
        this.token = null;
        localStorage.removeItem("token");
        router.push("/login");
      }
    },
    async changePassword(currentPassword, newPassword, confirmPassword) {
      await api.post("/Auth/change-password", {
        currentPassword,
        newPassword,
        confirmPassword,
      });
    },
    async requestPasswordReset(email) {
      const response = await api.post("/Auth/forgot-password", { email });
      return response.data.data;
    },
    async resetPassword(email, otp, newPassword, confirmPassword) {
      await api.post("/Auth/reset-password", {
        email,
        otp,
        newPassword,
        confirmPassword,
      });
    },
    async fetchStores() {
      const res = await api.get("/Stores");
      this.stores = res.data.data;
    },
    async socialLogin(provider, accessToken) {
      try {
        const res = await api.post(`/Auth/${provider}/login`, { accessToken });
        this.token = res.data.data.token;
        localStorage.setItem("token", this.token);
        router.push("/dashboard");
        return true;
      } catch (error) {
        console.error(`${provider} login failed`, error);
        return false;
      }
    },
  },
});

export { api };
