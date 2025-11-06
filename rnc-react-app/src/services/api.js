import axios from 'axios';

const API_BASE_URL = 'http://localhost:5066';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  withCredentials: true,
});

export const authService = {
  login: async (username, password) => {
    const response = await api.post('/api/account/login', { username, password });
    return response.data;
  },
  
  logout: async () => {
    await api.post('/api/account/logout');
  },
  
  getProfile: async () => {
    const response = await api.get('/api/account/profile');
    return response.data;
  },
};

export const rncService = {
  getAll: async (page = 1, pageSize = 10) => {
    const response = await api.get(`/api/rncs?page=${page}&pageSize=${pageSize}`);
    return response.data;
  },
  
  getById: async (id) => {
    const response = await api.get(`/api/rncs/${id}`);
    return response.data;
  },
  
  create: async (data) => {
    const response = await api.post('/api/rncs', data);
    return response.data;
  },
  
  update: async (id, data) => {
    const response = await api.put(`/api/rncs/${id}`, data);
    return response.data;
  },
  
  updateStatus: async (id, status) => {
    const response = await api.patch(`/api/rncs/${id}/status`, { status });
    return response.data;
  },
  
  delete: async (id) => {
    await api.delete(`/api/rncs/${id}`);
  },
  
  getDashboard: async () => {
    const response = await api.get('/api/rncs/dashboard');
    return response.data;
  },
};

export default api;
