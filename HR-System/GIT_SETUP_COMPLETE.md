# ✅ Git Setup - Next Steps

## 🎉 Git is Initialized!

Your project is now ready to push to GitHub.

---

## 📋 What I Did

✅ Initialized Git repository  
✅ Configured Git user  
✅ Added all files (excluding build files thanks to .gitignore)  
✅ Created initial commit  
✅ Set branch to 'main'  

---

## 🔗 Connect to Your GitHub Repository

You said you already created a repo called "HR-System" on GitHub.

### Step 1: Get Your Repository URL

Go to your GitHub repository and copy the URL. It will be one of:
- **HTTPS**: `https://github.com/YOUR_USERNAME/HR-System.git`
- **SSH**: `git@github.com:YOUR_USERNAME/HR-System.git`

Replace `YOUR_USERNAME` with your actual GitHub username.

### Step 2: Run This Command

**In PowerShell/Terminal, run:**

```bash
git remote add origin https://github.com/YOUR_USERNAME/HR-System.git
```

**Important**: Replace `YOUR_USERNAME` with your actual GitHub username!

### Step 3: Push to GitHub

```bash
git push -u origin main
```

---

## 🔐 If GitHub Asks for Authentication

### Option 1: Personal Access Token (Recommended)

1. Go to: https://github.com/settings/tokens
2. Click: **Generate new token** → **Generate new token (classic)**
3. Name: `HR-System-Deploy`
4. Check: `repo` (all repo permissions)
5. Click: **Generate token**
6. **COPY THE TOKEN** (you won't see it again!)
7. When pushing, use:
   - Username: Your GitHub username
   - Password: **The token you just copied** (not your GitHub password!)

### Option 2: GitHub CLI (Easier)

```bash
# Install GitHub CLI if you don't have it
winget install GitHub.cli

# Login
gh auth login

# Then push
git push -u origin main
```

---

## 📝 Complete Command Sequence

Here's what you need to run (replace YOUR_USERNAME):

```bash
# Connect to your repository
git remote add origin https://github.com/YOUR_USERNAME/HR-System.git

# Push to GitHub
git push -u origin main
```

---

## ✅ After Successful Push

You should see output like:
```
Enumerating objects: 150, done.
Counting objects: 100% (150/150), done.
Delta compression using up to 8 threads
Compressing objects: 100% (120/120), done.
Writing objects: 100% (150/150), 500 KB | 5.00 MB/s, done.
Total 150 (delta 45), reused 0 (delta 0)
To https://github.com/YOUR_USERNAME/HR-System.git
 * [new branch]      main -> main
```

---

## 🚀 Next Steps - Deploy!

Once code is pushed to GitHub:

### 1. Deploy Backend to Render
- Go to: https://render.com
- New Web Service → Connect your HR-System repo
- Root Directory: `Backend`
- Build: `dotnet publish -c Release -o out`
- Start: `dotnet out/HRSystemAPI.dll`

### 2. Deploy Frontend to Vercel
- Go to: https://vercel.com
- Import Project → Select HR-System repo
- Root Directory: `frontend`
- Environment Variable: `VITE_API_URL` = your Render backend URL

**Full guide**: See DEPLOYMENT_GUIDE.md

---

## 🔄 Future Updates

To push changes later:

```bash
git add .
git commit -m "Your update message"
git push
```

That's it! Vercel and Render will auto-deploy! ✨

---

## 🆘 Troubleshooting

### "remote origin already exists"
```bash
git remote remove origin
git remote add origin https://github.com/YOUR_USERNAME/HR-System.git
```

### "Authentication failed"
- Use Personal Access Token instead of password
- Or use GitHub CLI: `gh auth login`

### "Permission denied"
- Make sure the repository exists on GitHub
- Check the URL is correct
- Verify you have push access to the repo

---

**Ready? Copy your repository URL and run the commands above!** 🚀

