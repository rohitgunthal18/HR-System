import axios from 'axios';
import type {
  LoginRequest,
  LoginResponse,
  Employee,
  Department,
  Attendance,
  SalaryRecord,
  DashboardStats,
  HiringTrend,
  DepartmentGrowth,
} from '../types';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add token to requests
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Auth API
export const authAPI = {
  login: async (credentials: LoginRequest): Promise<LoginResponse> => {
    const response = await api.post<LoginResponse>('/auth/login', credentials);
    return response.data;
  },
  register: async (data: any) => {
    const response = await api.post('/auth/register', data);
    return response.data;
  },
};

// Employee API
export const employeeAPI = {
  getAll: async (): Promise<Employee[]> => {
    const response = await api.get<Employee[]>('/employees');
    return response.data;
  },
  getById: async (id: number): Promise<Employee> => {
    const response = await api.get<Employee>(`/employees/${id}`);
    return response.data;
  },
  create: async (employee: Partial<Employee>): Promise<Employee> => {
    const response = await api.post<Employee>('/employees', employee);
    return response.data;
  },
  createBulk: async (employees: Partial<Employee>[]): Promise<any> => {
    const response = await api.post('/employees/bulk', employees);
    return response.data;
  },
  update: async (id: number, employee: Partial<Employee>): Promise<any> => {
    const response = await api.put(`/employees/${id}`, { ...employee, id });
    return response.data;
  },
  delete: async (id: number): Promise<any> => {
    const response = await api.delete(`/employees/${id}`);
    return response.data;
  },
  deleteBulk: async (ids: number[]): Promise<any> => {
    const response = await api.post('/employees/delete-bulk', ids);
    return response.data;
  },
};

// Department API
export const departmentAPI = {
  getAll: async (): Promise<Department[]> => {
    const response = await api.get<Department[]>('/departments');
    return response.data;
  },
  getById: async (id: number): Promise<Department> => {
    const response = await api.get<Department>(`/departments/${id}`);
    return response.data;
  },
  create: async (department: Partial<Department>): Promise<Department> => {
    const response = await api.post<Department>('/departments', department);
    return response.data;
  },
  update: async (id: number, department: Partial<Department>): Promise<any> => {
    const response = await api.put(`/departments/${id}`, { ...department, id });
    return response.data;
  },
  delete: async (id: number): Promise<any> => {
    const response = await api.delete(`/departments/${id}`);
    return response.data;
  },
};

// Attendance API
export const attendanceAPI = {
  getAll: async (startDate?: string, endDate?: string): Promise<Attendance[]> => {
    const params = new URLSearchParams();
    if (startDate) params.append('startDate', startDate);
    if (endDate) params.append('endDate', endDate);
    const response = await api.get<Attendance[]>(`/attendance?${params.toString()}`);
    return response.data;
  },
  getByEmployee: async (employeeId: number): Promise<Attendance[]> => {
    const response = await api.get<Attendance[]>(`/attendance/employee/${employeeId}`);
    return response.data;
  },
  create: async (attendance: Partial<Attendance>): Promise<Attendance> => {
    const response = await api.post<Attendance>('/attendance', attendance);
    return response.data;
  },
  update: async (id: number, attendance: Partial<Attendance>): Promise<any> => {
    const response = await api.put(`/attendance/${id}`, { ...attendance, id });
    return response.data;
  },
  delete: async (id: number): Promise<any> => {
    const response = await api.delete(`/attendance/${id}`);
    return response.data;
  },
};

// Salary API
export const salaryAPI = {
  getAll: async (month?: string): Promise<SalaryRecord[]> => {
    const params = month ? `?month=${month}` : '';
    const response = await api.get<SalaryRecord[]>(`/salary${params}`);
    return response.data;
  },
  getByEmployee: async (employeeId: number): Promise<SalaryRecord[]> => {
    const response = await api.get<SalaryRecord[]>(`/salary/employee/${employeeId}`);
    return response.data;
  },
  create: async (salary: Partial<SalaryRecord>): Promise<SalaryRecord> => {
    const response = await api.post<SalaryRecord>('/salary', salary);
    return response.data;
  },
  update: async (id: number, salary: Partial<SalaryRecord>): Promise<any> => {
    const response = await api.put(`/salary/${id}`, { ...salary, id });
    return response.data;
  },
  delete: async (id: number): Promise<any> => {
    const response = await api.delete(`/salary/${id}`);
    return response.data;
  },
};

// Reports API
export const reportsAPI = {
  downloadEmployeeDirectoryPDF: () => {
    window.open(`${API_BASE_URL}/reports/employee-directory/pdf`, '_blank');
  },
  downloadEmployeeDirectoryExcel: () => {
    window.open(`${API_BASE_URL}/reports/employee-directory/excel`, '_blank');
  },
  downloadDepartmentReportPDF: () => {
    window.open(`${API_BASE_URL}/reports/departments/pdf`, '_blank');
  },
  downloadDepartmentReportExcel: () => {
    window.open(`${API_BASE_URL}/reports/departments/excel`, '_blank');
  },
  downloadAttendanceReportPDF: (startDate: string, endDate: string) => {
    window.open(`${API_BASE_URL}/reports/attendance/pdf?startDate=${startDate}&endDate=${endDate}`, '_blank');
  },
  downloadAttendanceReportExcel: (startDate: string, endDate: string) => {
    window.open(`${API_BASE_URL}/reports/attendance/excel?startDate=${startDate}&endDate=${endDate}`, '_blank');
  },
  downloadSalaryReportPDF: (month: string) => {
    window.open(`${API_BASE_URL}/reports/salary/pdf?month=${month}`, '_blank');
  },
  downloadSalaryReportExcel: (month: string) => {
    window.open(`${API_BASE_URL}/reports/salary/excel?month=${month}`, '_blank');
  },
};

// Analytics API
export const analyticsAPI = {
  getDashboardStats: async (): Promise<DashboardStats> => {
    const response = await api.get<DashboardStats>('/analytics/dashboard');
    return response.data;
  },
  getHiringTrends: async (months: number = 12): Promise<{ totalHired: number; hiringByMonth: HiringTrend[] }> => {
    const response = await api.get(`/analytics/hiring-trends?months=${months}`);
    return response.data;
  },
  getDepartmentGrowth: async (): Promise<DepartmentGrowth[]> => {
    const response = await api.get<DepartmentGrowth[]>('/analytics/department-growth');
    return response.data;
  },
  getAttendancePatterns: async (startDate?: string, endDate?: string) => {
    const params = new URLSearchParams();
    if (startDate) params.append('startDate', startDate);
    if (endDate) params.append('endDate', endDate);
    const response = await api.get(`/analytics/attendance-patterns?${params.toString()}`);
    return response.data;
  },
  getPerformanceMetrics: async () => {
    const response = await api.get('/analytics/performance-metrics');
    return response.data;
  },
};

export default api;

