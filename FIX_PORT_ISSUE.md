# 🔧 Port Issue Fixed!

## The Problem
The backend was running on port **5237** instead of **5000**!

## The Solution

### Option 1: Restart Backend (RECOMMENDED)
1. **Stop the backend** (Press Ctrl+C in the backend terminal)
2. **Start it again**:
   ```bash
   cd Backend
   dotnet run
   ```
3. **Verify** you see: `Now listening on: http://localhost:5000`

### Option 2: Check Current Port
Look at your backend terminal. It should show something like:
```
Now listening on: http://localhost:5237
```

If it shows **5237** or any port other than **5000**, you need to restart it.

## ✅ How to Verify It's Fixed

1. **Backend terminal** should show:
   ```
   Now listening on: http://localhost:5000
   ```

2. **Test the API** - Open in browser:
   ```
   http://localhost:5000/swagger
   ```
   You should see Swagger documentation.

3. **Test Login** - Now try logging in:
   - Username: `admin`
   - Password: `admin123`

## 🎯 Quick Test Commands

### Windows PowerShell:
```powershell
# Test if backend is responding
Invoke-WebRequest -Uri http://localhost:5000/swagger -UseBasicParsing
```

### Any Terminal with curl:
```bash
# Test login endpoint
curl -X POST http://localhost:5000/api/auth/login -H "Content-Type: application/json" -d "{\"username\":\"admin\",\"password\":\"admin123\"}"
```

If you get a response with a token, it's working! ✅

## 🚀 Fresh Start (If Still Having Issues)

Stop everything and start fresh:

1. **Close all terminals**

2. **Terminal 1 - Backend**:
   ```bash
   cd C:\Users\rohit\Desktop\HR-System\Backend
   dotnet run
   ```
   Wait for: "Now listening on: http://localhost:5000"

3. **Terminal 2 - Frontend**:
   ```bash
   cd C:\Users\rohit\Desktop\HR-System\frontend
   npm run dev
   ```
   Wait for: "Local: http://localhost:5173/"

4. **Open browser**: http://localhost:5173

5. **Click Login** → Enter admin/admin123

## 📊 Port Configuration

| Service  | Port | URL                      |
|----------|------|--------------------------|
| Backend  | 5000 | http://localhost:5000    |
| Frontend | 5173 | http://localhost:5173    |
| Swagger  | 5000 | http://localhost:5000/swagger |

## ⚠️ Common Issues

### "Connection Refused"
- Backend not running on port 5000
- **Solution**: Restart backend

### "Port already in use"
- Another app is using port 5000
- **Solution**: Find and close that app, or change port

### Backend shows different port
- launchSettings.json was wrong
- **Solution**: I already fixed it! Just restart backend

---

**After restarting, your login should work perfectly! 🎉**

