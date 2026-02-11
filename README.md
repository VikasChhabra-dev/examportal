# Exam Portal (React + .NET 8 + SQL Server)

## Tech
- React (Vite + Tailwind)
- .NET 8 Web API
- EF Core + SQL Server
- JWT Auth (Roles: Admin, Teacher, Student)

## Run Backend
1. Open `exam-portal-api` in Visual Studio 2022
2. Update SQL connection string in `appsettings.json`
3. Run the project
4. Swagger: `https://localhost:7251/swagger`

Demo users:
- admin@demo.com / Admin@123
- teacher@demo.com / Teacher@123
- student@demo.com / Student@123

## Run React
```bash
cd exam-portal-react
npm install
npm run dev
```
React: http://localhost:5174

## Features
### Admin
- Manage Classes
- Manage Subjects
- Manage Topics
- Create Teachers
- Create Students

### Teacher
- Question Bank (Add/Delete)
- Exams (Create/Publish)
- Exam Builder (Add/Remove Questions)
- Results (Export CSV)

### Student
- Published Exams
- Start/Resume Exam
- Timer + Auto-save (every 10 seconds)
- Auto-submit when time ends
- My Results
