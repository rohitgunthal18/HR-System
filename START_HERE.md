# 🚀 START HERE - Complete Setup Guide

## ⚠️ IMPORTANT: Follow These Steps in Order

### Step 1️⃣: Start the Backend (Terminal 1)

Open a **NEW** terminal and run:

```bash
cd Backend
dotnet run
```

**Wait for this message:**
```
Now listening on: http://localhost:5000
```

✅ **Backend is ready!** Keep this terminal running.

---

### Step 2️⃣: Start the Frontend (Terminal 2)

Open a **SECOND** terminal (keep the first one running) and run:

```bash
cd frontend
npm run dev
```

**Wait for this message:**
```
Local: http://localhost:5173/
```

✅ **Frontend is ready!**

---

### Step 3️⃣: Open Your Browser

Go to: **http://localhost:5173**

You should see a beautiful **home page** with:
- Hero section explaining the HR System
- Features showcase
- A "Login" button in the top right

---

## 🔑 Login Instructions

1. Click the **"Login"** button on the home page (or the "Get Started" button)
2. Enter credentials:
   - **Username**: `admin`
   - **Password**: `admin123`
3. Click "Sign In"
4. You'll be redirected to the Dashboard

---

## 🐛 Troubleshooting

### Error: "ERR_CONNECTION_REFUSED"
**Problem**: Backend is not running  
**Solution**: 
1. Make sure you started the backend (Step 1)
2. Check Terminal 1 shows "Now listening on: http://localhost:5000"
3. Test backend by visiting: http://localhost:5000/swagger

### Error: "Could not read package.json"
**Problem**: You're in the wrong directory  
**Solution**: 
```bash
cd frontend
npm run dev
```

### Error: "Invalid username or password"
**Problem**: Database might be corrupted or not created  
**Solution**:
1. Stop backend (Ctrl+C in Terminal 1)
2. Delete the file: `Backend/hrSystem.db`
3. Restart backend: `cd Backend` then `dotnet run`

### Backend won't start
**Problem**: Port 5000 is in use  
**Solution**: Stop any other applications using port 5000

---

## 📁 Directory Structure

```
HR-System/
├── Backend/          ← Backend API (.NET)
│   └── Run: dotnet run
├── frontend/         ← Frontend React app
│   └── Run: npm run dev
├── README.md
└── START_HERE.md    ← You are here!
```

---

## ✅ Quick Checklist

- [ ] Opened Terminal 1 → `cd Backend` → `dotnet run`
- [ ] Saw "Now listening on: http://localhost:5000"
- [ ] Opened Terminal 2 → `cd frontend` → `npm run dev`
- [ ] Saw "Local: http://localhost:5173/"
- [ ] Opened browser to http://localhost:5173
- [ ] See the home page with login button
- [ ] Clicked Login → Entered admin/admin123
- [ ] Successfully logged in to dashboard

---

## 🎯 What You'll See

### Home Page (http://localhost:5173)
- Beautiful gradient landing page
- "HR Management System" header
- "Modern HR Management Made Simple" hero
- Features grid showcasing all capabilities
- "Get Started" and "Login" buttons
- Demo credentials displayed

### After Login (http://localhost:5173/dashboard)
- Dashboard with statistics cards
- Sidebar navigation
- Recent employees table
- All menu options:
  - Dashboard
  - Employees
  - Departments
  - Attendance
  - Salary
  - Reports
  - Analytics

---

## 💡 Tips

1. **Keep both terminals running** - Don't close them
2. **Backend must start first** - Always start backend before frontend
3. **Use the correct directories** - Backend and frontend are separate folders
4. **Check ports** - Backend: 5000, Frontend: 5173
5. **Browser console** - Press F12 to see any errors

---

## 📞 Still Having Issues?

### Test Backend API:
1. Open: http://localhost:5000/swagger
2. You should see Swagger API documentation
3. Try the login endpoint there

### Test Frontend:
1. Press F12 in browser (Developer Tools)
2. Go to Console tab
3. Look for error messages
4. Check Network tab for failed requests

---

## 🎉 Success Indicators

✅ Terminal 1 shows: "Now listening on: http://localhost:5000"  
✅ Terminal 2 shows: "Local: http://localhost:5173/"  
✅ Browser shows beautiful home page  
✅ Login works and redirects to dashboard  
✅ No red errors in browser console  

**You're all set! Enjoy exploring the HR Management System! 🚀**

