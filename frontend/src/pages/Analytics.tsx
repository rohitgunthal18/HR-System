import React, { useEffect, useState } from 'react';
import { analyticsAPI } from '../services/api';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, PieChart, Pie, Cell, LineChart, Line } from 'recharts';
import type { HiringTrend, DepartmentGrowth } from '../types';

const Analytics: React.FC = () => {
  const [hiringTrends, setHiringTrends] = useState<HiringTrend[]>([]);
  const [departmentGrowth, setDepartmentGrowth] = useState<DepartmentGrowth[]>([]);
  const [performanceMetrics, setPerformanceMetrics] = useState<any>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchAnalytics();
  }, []);

  const fetchAnalytics = async () => {
    try {
      const [hiring, deptGrowth, performance] = await Promise.all([
        analyticsAPI.getHiringTrends(12),
        analyticsAPI.getDepartmentGrowth(),
        analyticsAPI.getPerformanceMetrics(),
      ]);
      setHiringTrends(hiring.hiringByMonth);
      setDepartmentGrowth(deptGrowth);
      setPerformanceMetrics(performance);
    } catch (error) {
      console.error('Error fetching analytics:', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
      </div>
    );
  }

  const COLORS = ['#0088FE', '#00C49F', '#FFBB28', '#FF8042', '#8884d8'];

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Analytics</h1>
        <p className="text-gray-600 mt-1">Insights and trends analysis</p>
      </div>

      {/* Performance Metrics Cards */}
      {performanceMetrics && (
        <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
          <div className="bg-white rounded-lg shadow-md p-6">
            <h3 className="text-sm font-medium text-gray-600">Total Employees</h3>
            <p className="text-3xl font-bold text-gray-900 mt-2">{performanceMetrics.overview.totalEmployees}</p>
          </div>
          <div className="bg-white rounded-lg shadow-md p-6">
            <h3 className="text-sm font-medium text-gray-600">Active Employees</h3>
            <p className="text-3xl font-bold text-green-600 mt-2">{performanceMetrics.overview.activeEmployees}</p>
          </div>
          <div className="bg-white rounded-lg shadow-md p-6">
            <h3 className="text-sm font-medium text-gray-600">Avg Salary</h3>
            <p className="text-3xl font-bold text-primary-600 mt-2">
              ${Math.round(performanceMetrics.overview.averageSalary).toLocaleString()}
            </p>
          </div>
          <div className="bg-white rounded-lg shadow-md p-6">
            <h3 className="text-sm font-medium text-gray-600">Attendance Rate</h3>
            <p className="text-3xl font-bold text-orange-600 mt-2">{performanceMetrics.overview.attendanceRate}%</p>
          </div>
        </div>
      )}

      {/* Hiring Trends Chart */}
      <div className="bg-white rounded-lg shadow-md p-6">
        <h2 className="text-lg font-semibold text-gray-900 mb-4">Hiring Trends (Last 12 Months)</h2>
        <ResponsiveContainer width="100%" height={300}>
          <LineChart data={hiringTrends}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis dataKey="monthName" />
            <YAxis />
            <Tooltip />
            <Legend />
            <Line type="monotone" dataKey="count" stroke="#0ea5e9" name="Employees Hired" strokeWidth={2} />
          </LineChart>
        </ResponsiveContainer>
      </div>

      {/* Department Distribution */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <div className="bg-white rounded-lg shadow-md p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Department Distribution</h2>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie
                data={performanceMetrics?.departmentDistribution || []}
                dataKey="employeeCount"
                nameKey="name"
                cx="50%"
                cy="50%"
                outerRadius={100}
                label={(entry) => `${entry.name} (${entry.percentage}%)`}
              >
                {performanceMetrics?.departmentDistribution.map((_: any, index: number) => (
                  <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                ))}
              </Pie>
              <Tooltip />
            </PieChart>
          </ResponsiveContainer>
        </div>

        <div className="bg-white rounded-lg shadow-md p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Gender Distribution</h2>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie
                data={performanceMetrics?.genderDistribution || []}
                dataKey="count"
                nameKey="gender"
                cx="50%"
                cy="50%"
                outerRadius={100}
                label={(entry) => `${entry.gender} (${entry.percentage}%)`}
              >
                {performanceMetrics?.genderDistribution.map((_: any, index: number) => (
                  <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                ))}
              </Pie>
              <Tooltip />
            </PieChart>
          </ResponsiveContainer>
        </div>
      </div>

      {/* Department Growth */}
      <div className="bg-white rounded-lg shadow-md p-6">
        <h2 className="text-lg font-semibold text-gray-900 mb-4">Department Growth</h2>
        <ResponsiveContainer width="100%" height={300}>
          <BarChart data={departmentGrowth}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis dataKey="name" />
            <YAxis />
            <Tooltip />
            <Legend />
            <Bar dataKey="currentEmployees" fill="#0ea5e9" name="Current Employees" />
            <Bar dataKey="recentHires" fill="#10b981" name="Recent Hires (3M)" />
          </BarChart>
        </ResponsiveContainer>
      </div>

      {/* Department Details Table */}
      <div className="bg-white rounded-lg shadow-md overflow-hidden">
        <div className="px-6 py-4 border-b border-gray-200">
          <h2 className="text-lg font-semibold text-gray-900">Department Details</h2>
        </div>
        <div className="overflow-x-auto">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Department</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Manager</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Active</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Total</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Recent Hires</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Avg Salary</th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {departmentGrowth.map((dept) => (
                <tr key={dept.id} className="hover:bg-gray-50">
                  <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">{dept.name}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{dept.managerName}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{dept.currentEmployees}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{dept.totalEmployees}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{dept.recentHires}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">
                    ${Math.round(dept.averageSalary).toLocaleString()}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default Analytics;

