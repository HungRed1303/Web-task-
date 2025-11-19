import axios from 'axios';

const API_URL = 'http://localhost:5096/api/tasks';

export const taskService = {
  // Lấy tất cả tasks
  getAllTasks: async () => {
    const response = await axios.get(API_URL);
    return response.data;
  },

  // Lấy tasks theo status
  getTasksByStatus: async (status) => {
    const response = await axios.get(`${API_URL}?status=${status}`);
    return response.data;
  },

  // Tạo task mới
  createTask: async (task) => {
    const response = await axios.post(API_URL, task);
    return response.data;
  },

  // Cập nhật task
  updateTask: async (id, task) => {
    const response = await axios.put(`${API_URL}/${id}`, task);
    return response.data;
  },

  // Xóa task
  deleteTask: async (id) => {
    await axios.delete(`${API_URL}/${id}`);
  }
};