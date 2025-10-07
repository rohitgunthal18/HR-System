export interface User {
  id: number;
  username: string;
  email: string;
  role: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  username: string;
  email: string;
  role: string;
}

export interface Employee {
  id: number;
  employeeCode: string;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  position: string;
  departmentId: number;
  departmentName?: string;
  dateOfJoining: string;
  dateOfBirth?: string;
  address: string;
  status: string;
  salary: number;
  gender: string;
}

export interface Department {
  id: number;
  name: string;
  description: string;
  managerName: string;
  employeeCount?: number;
}

export interface Attendance {
  id: number;
  employeeId: number;
  employeeName?: string;
  employeeCode?: string;
  date: string;
  checkInTime?: string;
  checkOutTime?: string;
  status: string;
  remarks?: string;
}

export interface SalaryRecord {
  id: number;
  employeeId: number;
  employeeName?: string;
  employeeCode?: string;
  basicSalary: number;
  allowances: number;
  deductions: number;
  netSalary: number;
  paymentDate: string;
  month: string;
  status: string;
  remarks?: string;
}

export interface DashboardStats {
  totalEmployees: number;
  activeEmployees: number;
  totalDepartments: number;
  todayAttendance: number;
  presentToday: number;
  recentEmployees: Array<{
    id: number;
    employeeCode: string;
    name: string;
    position: string;
    department: string;
    status: string;
    dateOfJoining: string;
  }>;
}

export interface HiringTrend {
  year: number;
  month: number;
  monthName: string;
  count: number;
  employees: Array<{
    id: number;
    employeeCode: string;
    name: string;
    position: string;
    department: string;
    dateOfJoining: string;
  }>;
}

export interface DepartmentGrowth {
  id: number;
  name: string;
  managerName: string;
  currentEmployees: number;
  totalEmployees: number;
  inactiveEmployees: number;
  recentHires: number;
  averageSalary: number;
  hiringTrendLast6Months: Array<{
    month: string;
    count: number;
  }>;
}

