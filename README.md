# 🏥 MediBook – מערכת זימון תורים

פרויקט סיום כיתה י – מערכת תורים דיגיטלית בנויה עם Blazor Server + Entity Framework + SQLite

---

## 🛠️ דרישות להתקנה

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (עם Workload: ASP.NET and web development)

---

## 🚀 הפעלת הפרויקט

### שלב 1 – פתח את הפרויקט
```
File → Open → Project/Solution → בחר MediBook.csproj
```

### שלב 2 – התקן את חבילות ה-NuGet
```
Tools → NuGet Package Manager → Package Manager Console
```
הרץ:
```
dotnet restore
```

### שלב 3 – צור את הדאטהבייס
ב-Package Manager Console:
```
Add-Migration InitialCreate
Update-Database
```

### שלב 4 – הרץ את הפרויקט
```
F5 או Ctrl+F5
```

האתר יפתח בכתובת: `https://localhost:5001`

---

## 👤 משתמשי ברירת מחדל

| תפקיד | אימייל | סיסמה |
|--------|--------|--------|
| Admin  | admin@medibook.com | Admin123! |
| User   | user@test.com | User123! |

---

## 📁 מבנה הפרויקט

```
MediBook/
│
├── Models/
│   ├── User.cs             ← מודל משתמש
│   ├── Doctor.cs           ← מודל רופא
│   └── Appointment.cs      ← מודל תור (עם enum Status)
│
├── Data/
│   └── AppDbContext.cs     ← Entity Framework + Seed Data
│
├── Services/
│   ├── AuthService.cs      ← התחברות, הרשמה, סשן
│   └── AppointmentService.cs ← כל לוגיקת התורים
│
├── Pages/
│   ├── Index.razor         ← דף ראשי
│   ├── Login.razor         ← התחברות + הרשמה
│   ├── BookAppointment.razor ← אשף קביעת תור (3 שלבים)
│   ├── MyAppointments.razor  ← התורים של המשתמש
│   └── Admin/
│       └── Dashboard.razor   ← לוח ניהול אדמין
│
├── Shared/
│   └── MainLayout.razor    ← Navbar + Layout כללי
│
├── wwwroot/css/
│   └── app.css             ← כל העיצוב
│
├── App.razor               ← Router ראשי
├── _Imports.razor          ← using גלובלי
├── Program.cs              ← DI + הגדרות
└── MediBook.csproj         ← NuGet packages
```

---

## ✨ פיצ'רים

### משתמש רגיל
- ✅ הרשמה והתחברות (BCrypt hashing)
- ✅ קביעת תור ב-3 שלבים (אשף)
- ✅ בחירת רופא לפי מחלקה
- ✅ שעות פנויות בלבד (בזמן אמת)
- ✅ צפייה בכל התורים + סינון
- ✅ ביטול תורים עתידיים

### אדמין
- ✅ לוח ניהול עם סטטיסטיקות
- ✅ ניהול כל התורים (אישור/ביטול)
- ✅ ניהול רופאים (הוספה/הסרה)
- ✅ רשימת משתמשים
- ✅ חיפוש בתורים

---

## 🔧 טכנולוגיות

| טכנולוגיה | שימוש |
|-----------|-------|
| Blazor Server | Frontend + Backend |
| Entity Framework Core 8 | ORM |
| SQLite | דאטהבייס |
| BCrypt.Net | הצפנת סיסמאות |
| C# 12 / .NET 8 | שפת תכנות |
"# MediBook2" 
