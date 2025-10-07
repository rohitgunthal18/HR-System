# Quick Start Guide

## 🚀 Getting Started in 3 Steps

### Step 1: Start the Backend API

Open a terminal and run:

```bash
cd Backend
dotnet run
```

✅ **Expected Output**: API should start at `http://localhost:5000`

The backend will:
- Automatically create the SQLite database (`hrSystem.db`)
- Seed initial data (departments and admin user)
- Start listening on port 5000

### Step 2: Start the Frontend

Open a **new terminal** (keep the backend running) and run:

```bash
cd frontend
npm run dev
```

✅ **Expected Output**: Frontend should start at `http://localhost:5173`

### Step 3: Login and Explore

1. Open your browser to `http://localhost:5173`
2. Login with the default credentials:
   - **Username**: `admin`
   - **Password**: `admin123`

3. Explore the features:
   - ✅ **Dashboard**: View system overview
   - ✅ **Employees**: Add, edit, delete employees (with bulk operations)
   - ✅ **Departments**: Manage departments
   - ✅ **Attendance**: Track attendance
   - ✅ **Salary**: Manage salary records
   - ✅ **Reports**: Generate PDF/Excel reports
   - ✅ **Analytics**: View charts and insights

## 📊 Sample Data

The system comes with 5 pre-configured departments:
- IT
- HR
- Finance
- Marketing
- Operations

You can add employees and other data through the UI!

## 🎯 Testing Key Features

### Test Employee Management
1. Go to **Employees** page
2. Click **"Add Employee"**
3. Fill in the form (all departments are available in dropdown)
4. Submit to create
5. Try editing and deleting employees
6. Select multiple employees and use **"Delete Selected"** for bulk operations

### Test Reports
1. Go to **Reports** page
2. Click **"Download PDF"** or **"Download Excel"** for any report
3. For Attendance/Salary reports, select the date range or month first

### Test Analytics
1. Go to **Analytics** page
2. View the dashboard with charts showing:
   - Hiring trends
   - Department distribution
   - Gender distribution
   - Department growth metrics

## 🐛 Troubleshooting

### Backend Issues

**Error**: "Unable to find package Microsoft.EntityFrameworkCore.Sqlite"
```bash
cd Backend
dotnet restore
```

**Error**: "Port 5000 is already in use"
- Stop any other applications using port 5000
- Or modify `Properties/launchSettings.json` to use a different port

### Frontend Issues

**Error**: "Cannot find module"
```bash
cd frontend
npm install
```

**Error**: "Port 5173 is already in use"
- The terminal will prompt you to use a different port automatically
- Or stop any other Vite applications

**Error**: "Network Error" or "Cannot connect to API"
- Make sure the backend is running on `http://localhost:5000`
- Check `frontend/src/services/api.ts` - API_BASE_URL should be `http://localhost:5000/api`

## 📹 Creating the Demo Video

Record a Loom video showing:

1. **Login** (0:00-0:30)
   - Show the login page
   - Enter credentials
   - Show successful login

2. **Dashboard** (0:30-1:00)
   - Show the dashboard statistics
   - Navigate through the sidebar

3. **Employee Management** (1:00-2:30)
   - Create a new employee
   - Edit an employee
   - Delete an employee
   - Show bulk delete (select multiple and delete)

4. **Other Modules** (2:30-4:00)
   - Departments: Create/Edit a department
   - Attendance: Show attendance records
   - Salary: Show salary records

5. **Reports** (4:00-5:00)
   - Generate Employee Directory PDF
   - Generate Department Report Excel
   - Generate Attendance Report with date range

6. **Analytics** (5:00-6:00)
   - Show hiring trends chart
   - Show department distribution
   - Show department growth table
   - Explain key metrics

7. **Wrap Up** (6:00-6:30)
   - Show logout
   - Summarize features

## 🎨 UI Highlights

- **Responsive Design**: Try resizing the browser window
- **Mobile Menu**: On mobile, click the hamburger menu
- **Dark Mode Tables**: Hover effects on table rows
- **Form Validation**: Try submitting empty forms
- **Search**: Use the search bar in Employees page
- **Status Badges**: Color-coded status indicators

## 📝 Next Steps

After testing the basic features, you can:

1. Add more employees to see better analytics
2. Add attendance records for employees
3. Add salary records for specific months
4. Generate reports with real data
5. Customize the system for your needs

## 🎯 Production Deployment

### Backend Deployment
1. Update `appsettings.json` with production settings
2. Change JWT secret key
3. Configure proper database (can keep SQLite or move to SQL Server)
4. Deploy to Azure, AWS, or any hosting service

### Frontend Deployment
1. Update API URL in `src/services/api.ts`
2. Run `npm run build`
3. Deploy the `dist` folder to Netlify, Vercel, or any static hosting

## 💡 Tips

- The system auto-generates the database on first run
- All passwords are securely hashed
- JWT tokens last 24 hours
- Reports download directly to your browser's download folder
- Use Chrome/Edge for best experience

---

**Need Help?** Check the main README.md for detailed documentation!

