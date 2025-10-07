# Demo Instructions - HR Management System

## 🎬 Quick Demo Run

### Step 1: Start Backend (Terminal 1)
```bash
cd Backend
dotnet run
```
Wait for: `Now listening on: http://localhost:5000`

### Step 2: Start Frontend (Terminal 2)
```bash
cd frontend
npm run dev
```
Wait for: `Local: http://localhost:5173/`

### Step 3: Open Browser
Navigate to: `http://localhost:5173`

**Login with:**
- Username: `admin`
- Password: `admin123`

---

## 🎥 Loom Video Demo Script (6-7 minutes)

### Introduction (30 seconds)
*"Hello! I'll demonstrate the HR Management System - a full-stack application with React TypeScript frontend and ASP.NET Core backend."*

### 1. Login & Authentication (30 seconds)
- Show the login page
- Enter credentials (admin/admin123)
- Explain JWT authentication
- Show successful redirect to dashboard

### 2. Dashboard Overview (45 seconds)
- **Point out key metrics:**
  - Total Employees
  - Active Employees
  - Departments
  - Present Today
- **Show Recent Employees table**
- **Navigate through sidebar** to show all modules

### 3. Employee Management - FULL CRUD (2 minutes)
#### Create Employee
- Click "Add Employee" button
- Fill in the form:
  - Employee Code: `EMP001`
  - First Name: `John`
  - Last Name: `Doe`
  - Email: `john.doe@company.com`
  - Phone: `123-456-7890`
  - Position: `Software Engineer`
  - Department: Select `IT`
  - Gender: `Male`
  - Date of Joining: Today's date
  - Salary: `75000`
  - Status: `Active`
- Click "Create"
- Show success message

#### Edit Employee
- Click edit icon on the created employee
- Change salary to `80000`
- Update and show changes

#### Single Delete
- Create another employee
- Delete it
- Show confirmation dialog

#### Bulk Delete
- Create 2-3 more employees
- Select multiple using checkboxes
- Click "Delete Selected"
- Show bulk deletion

#### Search Feature
- Type in search box
- Show filtered results

### 4. Departments (1 minute)
- Show pre-seeded departments (IT, HR, Finance, Marketing, Operations)
- Click "Add Department"
- Create new department:
  - Name: `Sales`
  - Description: `Sales and Business Development`
  - Manager: `Jane Smith`
- Show department card with employee count
- Edit department
- Show delete (mention it prevents deletion if employees exist)

### 5. Attendance (45 seconds)
- Show attendance records (may be empty initially)
- Demonstrate date filters
- Explain filtering by date range
- Show table with:
  - Employee Code
  - Name
  - Date
  - Check-in/Check-out times
  - Status badges (Present/Absent/Leave)

### 6. Salary Records (30 seconds)
- Show salary records
- Demonstrate month filter (YYYY-MM format)
- Show salary breakdown:
  - Basic Salary
  - Allowances
  - Deductions
  - Net Salary
  - Payment Status

### 7. Reports - PDF & Excel Export (1 minute)
- **Employee Directory:**
  - Click "Download PDF" - show PDF opens
  - Click "Download Excel" - show Excel downloads
  
- **Department Report:**
  - Download both formats
  
- **Attendance Report:**
  - Select date range (e.g., last 30 days)
  - Generate PDF and Excel
  
- **Salary Report:**
  - Select month (e.g., 2024-10)
  - Generate reports

*"All reports are professionally formatted with company branding and can be used for record-keeping."*

### 8. Analytics Dashboard (1 minute 30 seconds)
- **Show Performance Metrics cards:**
  - Total/Active Employees
  - Average Salary
  - Attendance Rate

- **Hiring Trends Chart:**
  - Explain the line chart showing hiring over last 12 months
  - Point out peaks and trends

- **Department Distribution:**
  - Show pie chart
  - Explain percentage distribution

- **Gender Distribution:**
  - Show pie chart with percentages

- **Department Growth Bar Chart:**
  - Explain current employees vs recent hires

- **Department Details Table:**
  - Show comprehensive metrics per department

### 9. Security & Features (30 seconds)
- Click user profile in sidebar
- Click logout
- Show redirect to login
- Mention:
  - JWT authentication
  - Password hashing with BCrypt
  - Protected routes
  - Role-based access (prepared for Admin/User roles)

### Conclusion (30 seconds)
*"This system demonstrates:*
- *Complete CRUD operations with validation*
- *Bulk actions for efficiency*
- *Professional PDF/Excel report generation*
- *Data visualization with charts*
- *Secure authentication*
- *Responsive design*
- *Modern tech stack: React TypeScript, ASP.NET Core 8, SQLite, TailwindCSS*

*Thank you for watching!"*

---

## 📊 Test Data Suggestions

To make your demo more impressive, create diverse employee data:

**Sample Employees:**
1. John Smith - IT - Software Engineer - $75,000
2. Sarah Johnson - HR - HR Manager - $85,000
3. Michael Brown - Finance - Financial Analyst - $70,000
4. Emily Davis - Marketing - Marketing Specialist - $65,000
5. David Wilson - Operations - Operations Manager - $80,000
6. Lisa Anderson - IT - Senior Developer - $95,000
7. James Taylor - Finance - Accountant - $60,000
8. Maria Garcia - Marketing - Content Writer - $55,000

This will show:
- Different departments
- Salary ranges
- Different positions
- Better analytics charts

---

## 🎯 Key Points to Emphasize

### Technical Excellence
✅ **Full Stack**: React TypeScript + ASP.NET Core  
✅ **Database**: SQLite with Entity Framework Core  
✅ **Security**: JWT + BCrypt password hashing  
✅ **Reports**: PDF (iTextSharp) + Excel (ClosedXML)  
✅ **Charts**: Recharts for data visualization  
✅ **Styling**: TailwindCSS for modern UI  
✅ **Architecture**: Clean separation of concerns  

### Business Features
✅ **Complete CRUD**: All operations with validation  
✅ **Bulk Operations**: Efficiency features  
✅ **Search & Filter**: Easy data discovery  
✅ **Reports**: Professional export capabilities  
✅ **Analytics**: Business insights with charts  
✅ **Responsive**: Works on all devices  

### Code Quality
✅ **TypeScript**: Type safety throughout  
✅ **Error Handling**: Comprehensive error management  
✅ **Validation**: Client and server-side  
✅ **Clean Code**: Well-organized structure  
✅ **Comments**: Self-documenting code  

---

## 🐛 Troubleshooting During Demo

**If Backend Fails:**
```bash
cd Backend
dotnet restore
dotnet build
dotnet run
```

**If Frontend Fails:**
```bash
cd frontend
npm install
npm run dev
```

**If Database Issues:**
- Delete `hrSystem.db` file
- Restart backend (it will recreate)

**If CORS Errors:**
- Ensure backend is running on port 5000
- Check frontend API URL in `src/services/api.ts`

---

## 📱 Recording Tips

1. **Screen Resolution**: 1920x1080 or 1280x720
2. **Browser Zoom**: 100% (or 125% for visibility)
3. **Close Extra Tabs**: Only demo tab open
4. **Browser**: Chrome or Edge (best compatibility)
5. **Mouse Visibility**: Enable in screen recording
6. **Audio**: Clear explanation, moderate pace
7. **No Typos**: Pre-plan what you'll type
8. **Smooth Movements**: Don't rush between clicks

---

## 🎬 Loom Recording Setup

1. Install [Loom Desktop App](https://www.loom.com/download)
2. Select "Screen + Camera" or "Screen Only"
3. Select the browser window
4. **Recommended Settings:**
   - Resolution: 1080p
   - Frame Rate: 30fps
   - Include System Audio: No
   - Include Microphone: Yes

---

## ✨ Bonus Points to Mention

- **Scalability**: Can easily switch from SQLite to SQL Server
- **Extensibility**: Easy to add new modules
- **Modern Stack**: Industry-standard technologies
- **Best Practices**: Following SOLID principles
- **API Documentation**: Swagger UI available at `/swagger`
- **Security**: Production-ready authentication
- **Performance**: Optimized queries and lazy loading
- **UX**: Intuitive interface with feedback

---

## 🎯 Final Checklist Before Recording

- [ ] Backend running on port 5000
- [ ] Frontend running on port 5173
- [ ] Browser window sized appropriately
- [ ] At least 5-8 test employees created
- [ ] Different departments represented
- [ ] Test data covers all scenarios
- [ ] PDF/Excel reports tested
- [ ] Charts showing meaningful data
- [ ] Audio equipment tested
- [ ] Script/talking points prepared
- [ ] Screen recording software ready

---

**Good luck with your demo! 🚀**

