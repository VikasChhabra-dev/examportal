import React from 'react';
import Sidebar from '../components/Sidebar';
import Topbar from '../components/Topbar';
export default function TeacherLayout({children}){const links=[{label:'Dashboard',to:'/teacher/dashboard'},{label:'Question Bank',to:'/teacher/questions'},{label:'Exams',to:'/teacher/exams'},{label:'Exam Builder',to:'/teacher/exam-builder'},{label:'Results',to:'/teacher/results'}];return (<div className='flex bg-gray-100 min-h-screen'><Sidebar links={links}/><div className='flex-1 flex flex-col'><Topbar title='Teacher Panel'/><div className='p-6'>{children}</div></div></div>);}
