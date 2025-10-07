import React, { useState } from 'react';
import { reportsAPI } from '../services/api';
import { FileText, Download, Calendar } from 'lucide-react';

const Reports: React.FC = () => {
  const [attendanceStartDate, setAttendanceStartDate] = useState('');
  const [attendanceEndDate, setAttendanceEndDate] = useState('');
  const [salaryMonth, setSalaryMonth] = useState('');

  const reports = [
    {
      title: 'Employee Directory',
      description: 'Complete list of all employees with details',
      icon: FileText,
      color: 'bg-blue-500',
      actions: [
        { label: 'Download PDF', onClick: () => reportsAPI.downloadEmployeeDirectoryPDF() },
        { label: 'Download Excel', onClick: () => reportsAPI.downloadEmployeeDirectoryExcel() },
      ],
    },
    {
      title: 'Department Report',
      description: 'Department-wise employee distribution',
      icon: FileText,
      color: 'bg-green-500',
      actions: [
        { label: 'Download PDF', onClick: () => reportsAPI.downloadDepartmentReportPDF() },
        { label: 'Download Excel', onClick: () => reportsAPI.downloadDepartmentReportExcel() },
      ],
    },
  ];

  const handleAttendanceReport = (format: 'pdf' | 'excel') => {
    if (!attendanceStartDate || !attendanceEndDate) {
      alert('Please select both start and end dates');
      return;
    }
    if (format === 'pdf') {
      reportsAPI.downloadAttendanceReportPDF(attendanceStartDate, attendanceEndDate);
    } else {
      reportsAPI.downloadAttendanceReportExcel(attendanceStartDate, attendanceEndDate);
    }
  };

  const handleSalaryReport = (format: 'pdf' | 'excel') => {
    if (!salaryMonth) {
      alert('Please select a month');
      return;
    }
    if (format === 'pdf') {
      reportsAPI.downloadSalaryReportPDF(salaryMonth);
    } else {
      reportsAPI.downloadSalaryReportExcel(salaryMonth);
    }
  };

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Reports</h1>
        <p className="text-gray-600 mt-1">Generate and download various reports</p>
      </div>

      {/* Standard Reports */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        {reports.map((report) => {
          const Icon = report.icon;
          return (
            <div key={report.title} className="bg-white rounded-lg shadow-md p-6">
              <div className="flex items-start gap-4">
                <div className={`${report.color} p-3 rounded-lg`}>
                  <Icon className="h-6 w-6 text-white" />
                </div>
                <div className="flex-1">
                  <h3 className="text-lg font-semibold text-gray-900">{report.title}</h3>
                  <p className="text-sm text-gray-600 mt-1">{report.description}</p>
                  <div className="flex gap-2 mt-4">
                    {report.actions.map((action) => (
                      <button
                        key={action.label}
                        onClick={action.onClick}
                        className="flex items-center gap-2 px-4 py-2 bg-primary-600 text-white rounded-lg hover:bg-primary-700 text-sm"
                      >
                        <Download className="h-4 w-4" />
                        {action.label}
                      </button>
                    ))}
                  </div>
                </div>
              </div>
            </div>
          );
        })}
      </div>

      {/* Attendance Report */}
      <div className="bg-white rounded-lg shadow-md p-6">
        <div className="flex items-start gap-4">
          <div className="bg-orange-500 p-3 rounded-lg">
            <Calendar className="h-6 w-6 text-white" />
          </div>
          <div className="flex-1">
            <h3 className="text-lg font-semibold text-gray-900">Attendance Report</h3>
            <p className="text-sm text-gray-600 mt-1">Generate attendance report for a date range</p>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4 mt-4">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Start Date</label>
                <input
                  type="date"
                  value={attendanceStartDate}
                  onChange={(e) => setAttendanceStartDate(e.target.value)}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-primary-500"
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">End Date</label>
                <input
                  type="date"
                  value={attendanceEndDate}
                  onChange={(e) => setAttendanceEndDate(e.target.value)}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-primary-500"
                />
              </div>
              <div className="flex items-end gap-2">
                <button
                  onClick={() => handleAttendanceReport('pdf')}
                  className="flex items-center gap-2 px-4 py-2 bg-primary-600 text-white rounded-lg hover:bg-primary-700 text-sm"
                >
                  <Download className="h-4 w-4" />
                  PDF
                </button>
                <button
                  onClick={() => handleAttendanceReport('excel')}
                  className="flex items-center gap-2 px-4 py-2 bg-primary-600 text-white rounded-lg hover:bg-primary-700 text-sm"
                >
                  <Download className="h-4 w-4" />
                  Excel
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Salary Report */}
      <div className="bg-white rounded-lg shadow-md p-6">
        <div className="flex items-start gap-4">
          <div className="bg-purple-500 p-3 rounded-lg">
            <FileText className="h-6 w-6 text-white" />
          </div>
          <div className="flex-1">
            <h3 className="text-lg font-semibold text-gray-900">Salary Report</h3>
            <p className="text-sm text-gray-600 mt-1">Generate salary report for a specific month</p>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mt-4">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Month (YYYY-MM)</label>
                <input
                  type="month"
                  value={salaryMonth}
                  onChange={(e) => setSalaryMonth(e.target.value)}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-primary-500"
                />
              </div>
              <div className="flex items-end gap-2">
                <button
                  onClick={() => handleSalaryReport('pdf')}
                  className="flex items-center gap-2 px-4 py-2 bg-primary-600 text-white rounded-lg hover:bg-primary-700 text-sm"
                >
                  <Download className="h-4 w-4" />
                  PDF
                </button>
                <button
                  onClick={() => handleSalaryReport('excel')}
                  className="flex items-center gap-2 px-4 py-2 bg-primary-600 text-white rounded-lg hover:bg-primary-700 text-sm"
                >
                  <Download className="h-4 w-4" />
                  Excel
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Reports;

