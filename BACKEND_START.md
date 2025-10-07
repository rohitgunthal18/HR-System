# Backend Startup Instructions

## Quick Start

1. **Delete old database** (if exists):
   ```bash
   cd Backend
   # Delete the file hrSystem.db if it exists
   ```

2. **Start the backend**:
   ```bash
   dotnet run
   ```

3. **Verify it's running**:
   - You should see: `Now listening on: http://localhost:5000`
   - Open browser to: `http://localhost:5000/swagger`
   - You should see the Swagger API documentation

## Testing the Login API

### Using Swagger:
1. Go to `http://localhost:5000/swagger`
2. Find `POST /api/Auth/login`
3. Click "Try it out"
4. Enter:
   ```json
   {
     "username": "admin",
     "password": "admin123"
   }
   ```
5. Click "Execute"
6. You should get a 200 response with a JWT token

### Using curl:
```bash
curl -X POST http://localhost:5000/api/auth/login -H "Content-Type: application/json" -d "{\"username\":\"admin\",\"password\":\"admin123\"}"
```

## Troubleshooting

### Issue: "Cannot connect to API"
**Solution**: Make sure backend is running on port 5000

### Issue: "Invalid username or password"
**Solution**: 
1. Stop the backend (Ctrl+C)
2. Delete `hrSystem.db` file
3. Restart backend with `dotnet run`
4. The database will be recreated with the admin user

### Issue: "Port 5000 already in use"
**Solution**:
1. Stop any other applications using port 5000
2. Or modify `Properties/launchSettings.json` to use a different port

### Issue: Database not created
**Solution**:
The database is automatically created on first run. Check for `hrSystem.db` file in the Backend folder.

## Admin Credentials

- **Username**: admin
- **Password**: admin123

These credentials are seeded into the database automatically on first run.

## API Endpoints

All endpoints are available at: `http://localhost:5000/api/`

- Auth: `/api/auth/login`, `/api/auth/register`
- Employees: `/api/employees`
- Departments: `/api/departments`
- Attendance: `/api/attendance`
- Salary: `/api/salary`
- Reports: `/api/reports`
- Analytics: `/api/analytics`

## CORS Configuration

The backend allows requests from:
- `http://localhost:3000`
- `http://localhost:5173`

If you're using a different port, update `Program.cs`:
```csharp
policy.WithOrigins("http://localhost:3000", "http://localhost:5173", "YOUR_PORT")
```

