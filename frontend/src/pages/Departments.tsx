import React, { useEffect, useState } from 'react';
import { departmentAPI } from '../services/api';
import type { Department } from '../types';
import { Plus, Edit, Trash2, X } from 'lucide-react';

const Departments: React.FC = () => {
  const [departments, setDepartments] = useState<Department[]>([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState<Department | null>(null);
  const [formData, setFormData] = useState({ name: '', description: '', managerName: '' });

  useEffect(() => {
    fetchDepartments();
  }, []);

  const fetchDepartments = async () => {
    try {
      const data = await departmentAPI.getAll();
      setDepartments(data);
    } catch (error) {
      console.error('Error fetching departments:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (editing) {
        await departmentAPI.update(editing.id, formData);
      } else {
        await departmentAPI.create(formData);
      }
      setShowModal(false);
      resetForm();
      fetchDepartments();
    } catch (error: any) {
      alert(error.response?.data?.message || 'Error saving department');
    }
  };

  const handleDelete = async (id: number) => {
    if (window.confirm('Are you sure?')) {
      try {
        await departmentAPI.delete(id);
        fetchDepartments();
      } catch (error: any) {
        alert(error.response?.data?.message || 'Error deleting department');
      }
    }
  };

  const handleEdit = (dept: Department) => {
    setEditing(dept);
    setFormData({ name: dept.name, description: dept.description, managerName: dept.managerName });
    setShowModal(true);
  };

  const resetForm = () => {
    setEditing(null);
    setFormData({ name: '', description: '', managerName: '' });
  };

  if (loading) {
    return <div className="flex justify-center p-12"><div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div></div>;
  }

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <div><h1 className="text-2xl font-bold">Departments</h1><p className="text-gray-600">Manage departments</p></div>
        <button onClick={() => { resetForm(); setShowModal(true); }} className="bg-primary-600 text-white px-4 py-2 rounded-lg hover:bg-primary-700 flex items-center gap-2"><Plus className="h-5 w-5" />Add Department</button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {departments.map((dept) => (
          <div key={dept.id} className="bg-white rounded-lg shadow-md p-6">
            <div className="flex justify-between items-start mb-4">
              <h3 className="text-lg font-semibold">{dept.name}</h3>
              <div className="flex gap-2">
                <button onClick={() => handleEdit(dept)} className="text-primary-600 hover:text-primary-900"><Edit className="h-4 w-4" /></button>
                <button onClick={() => handleDelete(dept.id)} className="text-red-600 hover:text-red-900"><Trash2 className="h-4 w-4" /></button>
              </div>
            </div>
            <p className="text-sm text-gray-600 mb-2">{dept.description}</p>
            <div className="border-t pt-4 mt-4">
              <p className="text-sm text-gray-500">Manager: <span className="font-medium text-gray-900">{dept.managerName}</span></p>
              <p className="text-sm text-gray-500 mt-1">Employees: <span className="font-medium text-gray-900">{dept.employeeCount || 0}</span></p>
            </div>
          </div>
        ))}
      </div>

      {showModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-lg max-w-md w-full p-6">
            <div className="flex justify-between items-center mb-4">
              <h2 className="text-xl font-bold">{editing ? 'Edit' : 'Add'} Department</h2>
              <button onClick={() => { setShowModal(false); resetForm(); }}><X className="h-6 w-6" /></button>
            </div>
            <form onSubmit={handleSubmit} className="space-y-4">
              <div><label className="block text-sm font-medium mb-1">Name *</label><input required value={formData.name} onChange={(e) => setFormData({ ...formData, name: e.target.value })} className="w-full px-3 py-2 border rounded-lg" /></div>
              <div><label className="block text-sm font-medium mb-1">Description</label><textarea value={formData.description} onChange={(e) => setFormData({ ...formData, description: e.target.value })} rows={3} className="w-full px-3 py-2 border rounded-lg" /></div>
              <div><label className="block text-sm font-medium mb-1">Manager Name *</label><input required value={formData.managerName} onChange={(e) => setFormData({ ...formData, managerName: e.target.value })} className="w-full px-3 py-2 border rounded-lg" /></div>
              <div className="flex justify-end gap-3 pt-4">
                <button type="button" onClick={() => { setShowModal(false); resetForm(); }} className="px-4 py-2 border rounded-lg">Cancel</button>
                <button type="submit" className="px-4 py-2 bg-primary-600 text-white rounded-lg hover:bg-primary-700">{editing ? 'Update' : 'Create'}</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default Departments;

