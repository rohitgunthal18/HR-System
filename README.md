# HR Management System

A comprehensive Employee Management System built with React.js (TypeScript) frontend and ASP.NET Web API backend with SQLite database.

## 🌟 Live Demo

- **Frontend**: [Coming Soon - Deploy to Vercel]
- **Backend API**: [Coming Soon - Deploy to Render]
- **Login**: admin / admin123

## 📋 Features

### Core Features
- **Authentication & Security**: JWT-based secure login system
- **Employee Management**: Complete CRUD operations with bulk actions
- **Department Management**: Organize employees by departments
- **Attendance Tracking**: Track employee attendance with date ranges
- **Salary Management**: Manage employee salaries and payment records
- **Reports**: Generate PDF/Excel reports for various data
- **Analytics Dashboard**: Visual insights with charts and metrics

### Bonus Features
- **Hiring Trend Analysis**: Track hiring patterns over time
- **Department Growth Tracking**: Monitor department expansion
- **Attendance Pattern Reports**: Analyze attendance statistics
- **Performance Metrics**: Comprehensive performance dashboards with PDF export

## 🛠️ Tech Stack

### Frontend
- React.js 18+ with TypeScript
- Vite (Build tool)
- React Router DOM (Routing)
- Axios (API calls)
- Recharts (Data visualization)
- TailwindCSS (Styling)
- Lucide React (Icons)

### Backend
- ASP.NET Core 8.0 Web API
- Entity Framework Core
- SQLite Database
- JWT Authentication
- BCrypt.Net (Password hashing)
- iTextSharp (PDF generation)
- ClosedXML (Excel generation)

## 🚀 Quick Start

### Prerequisites
- .NET SDK 8.0+
- Node.js 18+
- npm or yarn

### Local Development

#### Backend Setup
```bash
cd Backend
dotnet run
```
Backend runs on: `http://localhost:5000`

#### Frontend Setup
```bash
cd frontend
npm install
npm run dev
```
Frontend runs on: `http://localhost:5173`

### Default Credentials
- **Username**: admin  
- **Password**: admin123

## 📦 Deployment

### Deploy to Production

**Frontend (Vercel)** + **Backend (Render)**

📖 **[Complete Deployment Guide →](DEPLOYMENT_GUIDE.md)**

Quick steps:
1. Push code to GitHub
2. Deploy backend to Render
3. Deploy frontend to Vercel
4. Update environment variables

Total time: ~40 minutes | Cost: $0 (Free tier)

**Detailed Guides:**
- 📄 [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md) - Complete step-by-step guide
- ⚡ [QUICK_DEPLOY.md](QUICK_DEPLOY.md) - Quick checklist
- 📸 [DEPLOYMENT_SCREENSHOTS.md](DEPLOYMENT_SCREENSHOTS.md) - Visual guide with screenshots

## 📁 Project Structure

```
HR-System/
├── Backend/                 # ASP.NET Core API
│   ├── Controllers/        # API Controllers
│   ├── Models/            # Data Models
│   ├── Services/          # Business Logic
│   └── Data/              # Database Context
├── frontend/               # React TypeScript App
│   ├── src/
│   │   ├── components/   # Reusable Components
│   │   ├── pages/        # Page Components
│   │   ├── services/     # API Services
│   │   ├── context/      # React Context
│   │   └── types/        # TypeScript Types
│   └── public/
├── DEPLOYMENT_GUIDE.md    # Complete deployment guide
├── QUICK_DEPLOY.md        # Quick deployment checklist
└── README.md              # This file
```

## 🎯 Key Features

### 1. Employee Management
- ✅ Add, edit, delete single and multiple employees
- ✅ Advanced search and filtering
- ✅ Bulk operations support
- ✅ Complete employee profile management

### 2. Reports
- 📄 **Employee Directory**: PDF/Excel export
- 🏢 **Department Reports**: Department-wise statistics
- 📅 **Attendance Reports**: Customizable date ranges
- 💰 **Salary Reports**: Monthly salary breakdowns

### 3. Analytics
- 📊 **Dashboard**: Real-time statistics
- 📈 **Hiring Trends**: Visual representation of hiring patterns
- 🌱 **Department Growth**: Track department expansion
- 📉 **Attendance Patterns**: Analyze attendance statistics
- ⚡ **Performance Metrics**: Comprehensive KPIs

### 4. Security
- 🔐 JWT token-based authentication
- 🔒 Password hashing with BCrypt
- 👥 Role-based access control
- 🛡️ Protected API endpoints

## 🌐 API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration

### Employees
- `GET /api/employees` - Get all employees
- `POST /api/employees` - Create employee
- `PUT /api/employees/{id}` - Update employee
- `DELETE /api/employees/{id}` - Delete employee
- `POST /api/employees/bulk` - Bulk create
- `POST /api/employees/delete-bulk` - Bulk delete

### Other Endpoints
- Departments: `/api/departments`
- Attendance: `/api/attendance`
- Salary: `/api/salary`
- Reports: `/api/reports`
- Analytics: `/api/analytics`

Full API documentation available at: `http://localhost:5000/swagger`

## 🎨 Screenshots

### Home Page
Beautiful landing page with features showcase and call-to-action

### Dashboard
Real-time statistics and recent employee overview

### Employee Management
Complete CRUD with bulk operations and advanced search

### Reports
Professional PDF and Excel report generation

### Analytics
Interactive charts and data visualization

## 🔧 Configuration

### Environment Variables

**Frontend** (`frontend/.env.local`):
```env
VITE_API_URL=http://localhost:5000/api
```

**Backend** (`Backend/appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=hrSystem.db"
  },
  "Jwt": {
    "Key": "Your-Secret-Key",
    "Issuer": "HRSystemAPI",
    "Audience": "HRSystemClient"
  },
  "AllowedOrigins": [
    "http://localhost:5173"
  ]
}
```

## 🧪 Testing

### Test Login API
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'
```

### Test Frontend
1. Open: `http://localhost:5173`
2. Click Login
3. Enter: admin / admin123
4. Should redirect to dashboard

## 📊 Database Schema

- **Users**: Authentication and user management
- **Employees**: Employee records with all details
- **Departments**: Department information
- **Attendance**: Daily attendance tracking
- **SalaryRecords**: Salary payment records

Database created automatically on first run with seed data.

## 🚀 Production Deployment

### Frontend (Vercel)
- Automatic deployments on git push
- Global CDN
- HTTPS by default
- **Free tier available**

### Backend (Render)
- Automatic deployments on git push
- HTTPS by default
- Environment variable support
- **Free tier available** (with limitations)

**[→ See Complete Deployment Guide](DEPLOYMENT_GUIDE.md)**

## 🐛 Troubleshooting

### Backend Issues
- **Port conflict**: Change port in `launchSettings.json`
- **Database errors**: Delete `hrSystem.db` and restart

### Frontend Issues
- **API connection**: Check `VITE_API_URL` environment variable
- **CORS errors**: Verify backend `AllowedOrigins` configuration

### Deployment Issues
- **Vercel**: Check build logs and environment variables
- **Render**: Check service logs and build command

## 📝 License

This project is created for demonstration purposes.

## 👨‍💻 Author

Built with ❤️ using modern web technologies.

## 🎯 Next Steps

- [ ] Deploy to Vercel and Render
- [ ] Add custom domain
- [ ] Upgrade to PostgreSQL (production)
- [ ] Add email notifications
- [ ] Implement advanced analytics
- [ ] Mobile app version

## 📚 Documentation

- **[START_HERE.md](START_HERE.md)** - Local development guide
- **[DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md)** - Complete deployment guide
- **[QUICK_DEPLOY.md](QUICK_DEPLOY.md)** - Quick deployment checklist
- **[DEPLOYMENT_SCREENSHOTS.md](DEPLOYMENT_SCREENSHOTS.md)** - Visual deployment guide

## 💡 Support

Having issues? Check:
1. **[START_HERE.md](START_HERE.md)** for local setup
2. **[DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md)** for deployment
3. Browser console (F12) for frontend errors
4. Backend logs for API errors

---

**⭐ Star this repo if you found it helpful!**
