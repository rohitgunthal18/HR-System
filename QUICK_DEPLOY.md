# ⚡ Quick Deploy Checklist

Use this as a quick reference while deploying.

## ✅ Pre-Deployment Checklist

- [ ] Code is working locally
- [ ] Backend runs on http://localhost:5000
- [ ] Frontend runs on http://localhost:5173
- [ ] Login works with admin/admin123
- [ ] All features tested

## 📦 Step 1: Git Setup (5 min)

```bash
cd C:\Users\rohit\Desktop\HR-System
git init
git add .
git commit -m "Initial commit"
```

Create GitHub repo → Push code:
```bash
git remote add origin https://github.com/YOUR_USERNAME/hr-management-system.git
git branch -M main
git push -u origin main
```

## 🔴 Step 2: Deploy Backend (Render) (15 min)

1. **Go to**: https://render.com
2. **Sign up** with GitHub
3. **New Web Service** → Connect repository
4. **Configure**:
   - Root Directory: `Backend`
   - Build: `dotnet publish -c Release -o out`
   - Start: `dotnet out/HRSystemAPI.dll`
   - Instance: Free
5. **Environment Variables**:
   ```
   ASPNETCORE_ENVIRONMENT = Production
   Jwt__Key = YourSuperSecretKeyForJWTTokenGenerationMustBeAtLeast32CharactersLong!
   Jwt__Issuer = HRSystemAPI
   Jwt__Audience = HRSystemClient
   ```
6. **Deploy** → Wait 5-10 min
7. **Copy URL**: `https://your-app.onrender.com`
8. **Test**: Open `https://your-app.onrender.com/swagger`

## 🔵 Step 3: Deploy Frontend (Vercel) (10 min)

1. **Go to**: https://vercel.com
2. **Sign up** with GitHub
3. **Import Project** → Select repository
4. **Configure**:
   - Framework: Vite
   - Root Directory: `frontend`
   - Build: `npm run build`
   - Output: `dist`
5. **Environment Variable**:
   ```
   VITE_API_URL = https://your-backend.onrender.com/api
   ```
   (Use your actual Render URL!)
6. **Deploy** → Wait 2-3 min
7. **Copy URL**: `https://your-app.vercel.app`

## 🔄 Step 4: Update CORS (5 min)

1. **Go to** Render dashboard
2. **Click** your backend service
3. **Environment** tab
4. **Add variable**:
   ```
   AllowedOrigins__1 = https://your-app.vercel.app
   ```
   (Use your actual Vercel URL!)
5. **Save** → Wait for redeploy

## ✅ Step 5: Test (5 min)

1. Open: `https://your-app.vercel.app`
2. Click **Login**
3. Enter: `admin` / `admin123`
4. Should see dashboard! 🎉

## 🎯 Your Live URLs

**Frontend**: ___________________________  
**Backend**: ___________________________  
**API Docs**: _________________________/swagger

## 🚀 Future Updates

```bash
git add .
git commit -m "Your changes"
git push origin main
```

Both deploy automatically! ✨

## ⚠️ Common Issues

**"Connection Refused"**  
→ Check VITE_API_URL in Vercel environment variables

**"Login Fails"**  
→ Check Render logs, might be sleeping (wait 30s)

**"Backend Slow"**  
→ Free tier sleeps, first request takes 30s

## 💡 Pro Tips

- Keep Swagger open to test API: `backend-url/swagger`
- Check deployment logs if something fails
- Use Render logs tab for backend debugging
- Clear browser cache if changes don't appear

---

**Time**: ~40 minutes total  
**Cost**: $0 (both free tiers)  
**Result**: Live app accessible worldwide! 🌍

