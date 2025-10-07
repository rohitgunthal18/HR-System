import React, { useEffect, useState } from 'react';
import { salaryAPI } from '../services/api';
import type { SalaryRecord } from '../types';

const Salary: React.FC = () => {
  const [salaries, setSalaries] = useState<SalaryRecord[]>([]);
  const [loading, setLoading] = useState(true);
  const [month, setMonth] = useState('');

  useEffect(() => {
    fetchSalaries();
  }, []);

  const fetchSalaries = async () => {
    try {
      const data = await salaryAPI.getAll(month);
      setSalaries(data);
    } catch (error) {
      console.error('Error fetching salaries:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleFilter = () => {
    setLoading(true);
    fetchSalaries();
  };

  if (loading) {
    return <div className="flex justify-center p-12"><div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div></div>;
  }

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <div><h1 className="text-2xl font-bold">Salary Records</h1><p className="text-gray-600">Manage employee salaries</p></div>
      </div>

      <div className="bg-white rounded-lg shadow-md p-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div><label className="block text-sm font-medium mb-1">Month (YYYY-MM)</label><input type="month" value={month} onChange={(e) => setMonth(e.target.value)} className="w-full px-3 py-2 border rounded-lg" /></div>
          <div className="flex items-end"><button onClick={handleFilter} className="w-full bg-primary-600 text-white px-4 py-2 rounded-lg hover:bg-primary-700">Filter</button></div>
        </div>
      </div>

      <div className="bg-white rounded-lg shadow-md overflow-hidden">
        <table className="min-w-full divide-y divide-gray-200">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Code</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Name</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Month</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Basic</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Allowances</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Deductions</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Net Salary</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
            </tr>
          </thead>
          <tbody className="bg-white divide-y divide-gray-200">
            {salaries.map((sal) => (
              <tr key={sal.id} className="hover:bg-gray-50">
                <td className="px-6 py-4 whitespace-nowrap text-sm">{sal.employeeCode}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm">{sal.employeeName}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm">{sal.month}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm">${sal.basicSalary.toLocaleString()}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm">${sal.allowances.toLocaleString()}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm">${sal.deductions.toLocaleString()}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm font-semibold">${sal.netSalary.toLocaleString()}</td>
                <td className="px-6 py-4 whitespace-nowrap"><span className={`px-2 py-1 text-xs rounded-full ${sal.status === 'Paid' ? 'bg-green-100 text-green-800' : 'bg-yellow-100 text-yellow-800'}`}>{sal.status}</span></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default Salary;

