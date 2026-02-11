import React from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import Login from './pages/Login';
import RoleRoute from './routes/RoleRoute';

import AdminDashboard from './pages/admin/AdminDashboard';
import TeacherDashboard from './pages/teacher/TeacherDashboard';
import StudentDashboard from './pages/student/StudentDashboard';

import PublishedExams from './pages/student/PublishedExams';
import AttemptExam from './pages/student/AttemptExam';
import MyResults from './pages/student/MyResults';

import Exams from './pages/teacher/Exams';
import Questions from './pages/teacher/Questions';
import Results from './pages/teacher/Results';
import ExamBuilder from './pages/teacher/ExamBuilder';

import Classes from './pages/admin/Classes';
import Subjects from './pages/admin/Subjects';
import Topics from './pages/admin/Topics';
import Teachers from './pages/admin/Teachers';
import Students from './pages/admin/Students';

export default function App(){
  return (
    <BrowserRouter>
      <Routes>
        <Route path='/' element={<Navigate to='/login'/>} />
        <Route path='/login' element={<Login/>} />

        <Route path='/admin/dashboard' element={<RoleRoute role='Admin'><AdminDashboard/></RoleRoute>} />
        <Route path='/admin/classes' element={<RoleRoute role='Admin'><Classes/></RoleRoute>} />
        <Route path='/admin/subjects' element={<RoleRoute role='Admin'><Subjects/></RoleRoute>} />
        <Route path='/admin/topics' element={<RoleRoute role='Admin'><Topics/></RoleRoute>} />
        <Route path='/admin/teachers' element={<RoleRoute role='Admin'><Teachers/></RoleRoute>} />
        <Route path='/admin/students' element={<RoleRoute role='Admin'><Students/></RoleRoute>} />

        <Route path='/teacher/dashboard' element={<RoleRoute role='Teacher'><TeacherDashboard/></RoleRoute>} />
        <Route path='/teacher/questions' element={<RoleRoute role='Teacher'><Questions/></RoleRoute>} />
        <Route path='/teacher/exams' element={<RoleRoute role='Teacher'><Exams/></RoleRoute>} />
        <Route path='/teacher/exam-builder' element={<RoleRoute role='Teacher'><ExamBuilder/></RoleRoute>} />
        <Route path='/teacher/results' element={<RoleRoute role='Teacher'><Results/></RoleRoute>} />

        <Route path='/student/dashboard' element={<RoleRoute role='Student'><StudentDashboard/></RoleRoute>} />
        <Route path='/student/published-exams' element={<RoleRoute role='Student'><PublishedExams/></RoleRoute>} />
        <Route path='/student/attempt/:examId/:attemptId' element={<RoleRoute role='Student'><AttemptExam/></RoleRoute>} />
        <Route path='/student/my-results' element={<RoleRoute role='Student'><MyResults/></RoleRoute>} />

        <Route path='*' element={<Navigate to='/login'/>} />
      </Routes>
    </BrowserRouter>
  );
}
