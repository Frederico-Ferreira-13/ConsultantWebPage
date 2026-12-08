import axios from "axios";
import type {
  AxiosError,
  InternalAxiosRequestConfig,
} from "axios";

import { API_BASE_URL } from "../../config/api";

const api = axios.create({
  baseURL: API_BASE_URL,
});

api.interceptors.request.use(
  (config: InternalAxiosRequestConfig) => {
    const token = localStorage.getItem("token");

    if (token) {
      config.headers.set(
        "Authorization",
        `Bearer ${token}`
      );
    }

    return config;
  }
);

api.interceptors.response.use(
  (response) => response,

  (error: AxiosError) => {
    const status = error.response?.status;
    const requestUrl = error.config?.url ?? "";

    const isLoginRequest =
      /\/auth\/login(?:\?|$)/i.test(requestUrl);

    const isAlreadyOnLoginPage =
      window.location.pathname === "/login";

    if (
      status === 401 &&
      !isLoginRequest &&
      !isAlreadyOnLoginPage
    ) {
      window.location.assign("/login");
    }

    return Promise.reject(error);
  }
);

export default api;