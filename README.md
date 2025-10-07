#  HR Management System

A comprehensive, full-stack Human Resource Management System built with modern web technologies. This application provides a complete solution for managing employees, departments, attendance, salaries, and generating insightful reports and analytics.

##  Live Demo

**[View Live Project](https://hr-system-3n45.vercel.app/)**

### Demo Credentials
- **Username:** admin
- **Password:** admin123

---

##  Features

### Core Functionality
-  **Secure Authentication** - JWT-based user authentication
-  **Employee Management** - Complete CRUD operations for employee records
-  **Department Management** - Organize and manage departments
-  **Attendance Tracking** - Monitor and record employee attendance
-  **Salary Management** - Handle salary records and payments
-  **Reports Generation** - Export data to PDF and Excel formats
-  **Analytics Dashboard** - Visual insights with charts and metrics

### Advanced Features
-  Hiring trend analysis
-  Department growth tracking
-  Attendance pattern reports
-  Performance metrics visualization
-  Responsive design for all devices
-  Form validation and error handling
-  Modern, intuitive user interface

---

##  Tech Stack

### Frontend
- **Framework:** React.js with TypeScript
- **Build Tool:** Vite
- **Styling:** Tailwind CSS
- **UI Components:** Headless UI
- **Icons:** Heroicons, Lucide React
- **Charts:** Recharts
- **HTTP Client:** Axios
- **Routing:** React Router DOM
- **Date Handling:** date-fns

### Backend
- **Framework:** ASP.NET Core Web API (.NET 8.0)
- **Database:** SQLite with Entity Framework Core
- **Authentication:** JWT (JSON Web Tokens)
- **Password Hashing:** BCrypt.Net
- **PDF Generation:** iTextSharp.LGPLv2.Core
- **Excel Generation:** ClosedXML
- **API Documentation:** Swagger/OpenAPI

### Deployment
- **Frontend Hosting:** Vercel
- **Backend Hosting:** Render
- **Version Control:** Git & GitHub
- **CI/CD:** Automated deployment pipelines

---

##  Project Structure

\\\
HR-System/
 Backend/                 # ASP.NET Web API
    Controllers/        # API endpoints
    Models/            # Data models
    Services/          # Business logic
    Data/              # Database context
    Dockerfile         # Container configuration

 frontend/              # React TypeScript Application
    src/
       components/   # Reusable UI components
       pages/        # Application pages
       services/     # API integration
       context/      # React context (Auth)
       types/        # TypeScript definitions
    vercel.json       # Vercel deployment config

 README.md             # Project documentation
\\\

---

##  Local Development Setup

### Prerequisites
- Node.js 18+ and npm
- .NET 8.0 SDK
- Git

### Frontend Setup

\\\ash
# Navigate to frontend directory
cd frontend

# Install dependencies
npm install

# Start development server
npm run dev
\\\

The frontend will run on \http://localhost:5173\

### Backend Setup

\\\ash
# Navigate to backend directory
cd Backend

# Restore dependencies
dotnet restore

# Run the application
dotnet run
\\\

The backend API will run on \http://localhost:5000\
API documentation available at \http://localhost:5000/swagger\

---

##  Deployment

### Frontend (Vercel)
1. Connect your GitHub repository to Vercel
2. Set **Root Directory** to \rontend\
3. Add environment variable: \VITE_API_URL=<your-backend-url>/api\
4. Deploy automatically on push to main branch

### Backend (Render)
1. Create a new Web Service on Render
2. Connect your GitHub repository
3. Select **Docker** as the environment
4. Set **Root Directory** to \Backend\
5. Add environment variables:
   - \ASPNETCORE_ENVIRONMENT=Production\
   - \Jwt__Key=<your-secret-key>\
   - \Jwt__Issuer=HRSystemAPI\
   - \Jwt__Audience=HRSystemClient\
   - \AllowedOrigins__0=<your-vercel-url>\

---

##  Screenshots

![Dashboard](https://via.placeholder.com/800x400?text=Dashboard+View)
![Employee Management](https://via.placeholder.com/800x400?text=Employee+Management)
![Analytics](https://via.placeholder.com/800x400?text=Analytics+Dashboard)

---

##  Developer

**Rohit Gunthal**

 **Contact:** [rohitgunthal1819@gmail.com](mailto:rohitgunthal1819@gmail.com)

---

##  License & Usage

**Copyright  2024 Rohit Gunthal. All Rights Reserved.**

### Terms of Use

This project is provided for **educational and demonstration purposes**. 

 **Important:**
- This code is **proprietary** and may not be used, copied, modified, or distributed without explicit permission.
- If you wish to use this code for any purpose, please **contact the developer first** at [rohitgunthal1819@gmail.com](mailto:rohitgunthal1819@gmail.com).
- **Commercial use is strictly prohibited** without written consent.
- **Forking, cloning, or copying for personal/commercial projects without permission is not allowed**.

### Viewing & Learning
- You are welcome to **view** the code for learning purposes
- You may **reference** this project in your portfolio or resume
- **Please provide proper attribution** if discussing or presenting this project

### Requesting Permission
To request permission for any use of this code:
1. Email [rohitgunthal1819@gmail.com](mailto:rohitgunthal1819@gmail.com)
2. Describe your intended use
3. Wait for written approval before proceeding

---

##  Acknowledgments

- Built with modern web development best practices
- Designed with user experience in mind
- Deployed using industry-standard platforms

---

##  Support

If you find this project helpful or interesting, please consider:
- Giving it a star on GitHub
- Sharing it with others
- Providing feedback

For questions, suggestions, or permission requests, contact: **rohitgunthal1819@gmail.com**

---

**Made with  by Rohit Gunthal**

