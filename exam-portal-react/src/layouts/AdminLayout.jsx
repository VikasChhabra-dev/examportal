import React from 'react';
import Sidebar from '../components/Sidebar';
import Topbar from '../components/Topbar';
export default function AdminLayout({children}){const links=[{label:'Dashboard',to:'/admin/dashboard'},{label:'Classes',to:'/admin/classes'},{label:'Subjects',to:'/admin/subjects'},{label:'Topics',to:'/admin/topics'},{label:'Teachers',to:'/admin/teachers'},{label:'Students',to:'/admin/students'}];return (<div className='flex bg-gray-100 min-h-screen'><Sidebar links={links}/><div className='flex-1 flex flex-col'><Topbar title='Admin Panel'/><div className='p-6'>{children}</div></div></div>);}
