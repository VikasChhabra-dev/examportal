import React from 'react';
import Sidebar from '../components/Sidebar';
import Topbar from '../components/Topbar';
export default function StudentLayout({children}){const links=[{label:'Dashboard',to:'/student/dashboard'},{label:'Published Exams',to:'/student/published-exams'},{label:'My Results',to:'/student/my-results'}];return (<div className='flex bg-gray-100 min-h-screen'><Sidebar links={links}/><div className='flex-1 flex flex-col'><Topbar title='Student Panel'/><div className='p-6'>{children}</div></div></div>);}
