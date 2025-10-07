import React from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { 
  Users, 
  Building2, 
  Calendar, 
  DollarSign, 
  FileText, 
  BarChart3,
  Shield,
  Zap,
  CheckCircle,
  ArrowRight
} from 'lucide-react';

const Home: React.FC = () => {
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();

  React.useEffect(() => {
    if (isAuthenticated) {
      navigate('/dashboard');
    }
  }, [isAuthenticated, navigate]);

  const features = [
    {
      icon: Users,
      title: 'Employee Management',
      description: 'Complete CRUD operations with bulk actions and advanced search',
    },
    {
      icon: Building2,
      title: 'Department Management',
      description: 'Organize and manage departments with employee tracking',
    },
    {
      icon: Calendar,
      title: 'Attendance Tracking',
      description: 'Monitor employee attendance with comprehensive reports',
    },
    {
      icon: DollarSign,
      title: 'Salary Management',
      description: 'Manage payroll and salary records efficiently',
    },
    {
      icon: FileText,
      title: 'Reports Generation',
      description: 'Generate professional PDF and Excel reports',
    },
    {
      icon: BarChart3,
      title: 'Analytics Dashboard',
      description: 'Visual insights with charts and performance metrics',
    },
  ];

  const benefits = [
    'JWT-based secure authentication',
    'Real-time data synchronization',
    'Bulk operations for efficiency',
    'Professional report exports',
    'Responsive design for all devices',
    'Role-based access control',
  ];

  return (
    <div className="min-h-screen bg-gradient-to-br from-primary-500 via-primary-600 to-primary-700">
      {/* Header */}
      <header className="bg-white/10 backdrop-blur-md border-b border-white/20">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center py-4">
            <div className="flex items-center space-x-3">
              <div className="bg-white rounded-lg p-2">
                <Users className="h-6 w-6 text-primary-600" />
              </div>
              <h1 className="text-2xl font-bold text-white">HR Management System</h1>
            </div>
            <button
              onClick={() => navigate('/login')}
              className="bg-white text-primary-600 px-6 py-2 rounded-lg font-medium hover:bg-gray-100 transition-colors flex items-center gap-2"
            >
              Login
              <ArrowRight className="h-4 w-4" />
            </button>
          </div>
        </div>
      </header>

      {/* Hero Section */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-20">
        <div className="text-center">
          <div className="inline-flex items-center justify-center p-2 bg-white/10 backdrop-blur-sm rounded-full mb-6">
            <Shield className="h-8 w-8 text-white mr-2" />
            <span className="text-white font-medium pr-3">Secure & Reliable</span>
          </div>
          
          <h2 className="text-5xl md:text-6xl font-bold text-white mb-6">
            Modern HR Management
            <br />
            <span className="text-primary-100">Made Simple</span>
          </h2>
          
          <p className="text-xl text-primary-50 mb-8 max-w-2xl mx-auto">
            Streamline your HR operations with our comprehensive employee management system. 
            Track attendance, manage payroll, and generate insightful reports - all in one place.
          </p>

          <div className="flex flex-col sm:flex-row gap-4 justify-center items-center">
            <button
              onClick={() => navigate('/login')}
              className="bg-white text-primary-600 px-8 py-4 rounded-lg font-semibold text-lg hover:bg-gray-100 transition-all transform hover:scale-105 shadow-xl flex items-center gap-2"
            >
              Get Started
              <ArrowRight className="h-5 w-5" />
            </button>
            <div className="text-primary-50 text-sm">
              Demo: <span className="font-semibold">admin</span> / <span className="font-semibold">admin123</span>
            </div>
          </div>
        </div>
      </section>

      {/* Features Grid */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-16">
        <div className="text-center mb-12">
          <h3 className="text-3xl font-bold text-white mb-4">Powerful Features</h3>
          <p className="text-primary-100 text-lg">Everything you need to manage your workforce efficiently</p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
          {features.map((feature, index) => {
            const Icon = feature.icon;
            return (
              <div
                key={index}
                className="bg-white/10 backdrop-blur-md border border-white/20 rounded-xl p-6 hover:bg-white/15 transition-all transform hover:scale-105"
              >
                <div className="bg-white/20 rounded-lg p-3 w-fit mb-4">
                  <Icon className="h-6 w-6 text-white" />
                </div>
                <h4 className="text-xl font-semibold text-white mb-2">{feature.title}</h4>
                <p className="text-primary-100">{feature.description}</p>
              </div>
            );
          })}
        </div>
      </section>

      {/* Benefits Section */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-16">
        <div className="bg-white/10 backdrop-blur-md border border-white/20 rounded-2xl p-8 md:p-12">
          <div className="grid md:grid-cols-2 gap-8 items-center">
            <div>
              <div className="inline-flex items-center gap-2 bg-white/20 rounded-full px-4 py-2 mb-4">
                <Zap className="h-5 w-5 text-yellow-300" />
                <span className="text-white font-medium">Why Choose Us</span>
              </div>
              <h3 className="text-3xl font-bold text-white mb-4">
                Built for Modern Businesses
              </h3>
              <p className="text-primary-100 mb-6">
                Our HR Management System is designed with the latest technologies 
                and best practices to ensure security, scalability, and ease of use.
              </p>
              <button
                onClick={() => navigate('/login')}
                className="bg-white text-primary-600 px-6 py-3 rounded-lg font-semibold hover:bg-gray-100 transition-colors inline-flex items-center gap-2"
              >
                Try It Now
                <ArrowRight className="h-4 w-4" />
              </button>
            </div>
            
            <div className="space-y-3">
              {benefits.map((benefit, index) => (
                <div key={index} className="flex items-center gap-3 bg-white/10 rounded-lg p-3">
                  <CheckCircle className="h-5 w-5 text-green-300 flex-shrink-0" />
                  <span className="text-white">{benefit}</span>
                </div>
              ))}
            </div>
          </div>
        </div>
      </section>

      {/* Tech Stack */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-16 mb-20">
        <div className="text-center">
          <h3 className="text-3xl font-bold text-white mb-4">Built With Modern Technology</h3>
          <p className="text-primary-100 mb-8">Powered by industry-leading tools and frameworks</p>
          
          <div className="flex flex-wrap justify-center gap-4">
            {['React + TypeScript', 'ASP.NET Core', 'SQLite', 'TailwindCSS', 'JWT Auth', 'Entity Framework'].map((tech) => (
              <div key={tech} className="bg-white/20 backdrop-blur-sm px-6 py-3 rounded-full">
                <span className="text-white font-medium">{tech}</span>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Footer */}
      <footer className="bg-white/10 backdrop-blur-md border-t border-white/20 py-8">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="text-center text-primary-100">
            <p className="mb-2">© 2024 HR Management System. All rights reserved.</p>
            <p className="text-sm">Built with ❤️ using React, TypeScript, and ASP.NET Core</p>
          </div>
        </div>
      </footer>
    </div>
  );
};

export default Home;

