import React from 'react';
import { getAuth, logout } from '../auth/authStorage';
export default function Topbar({title}){const a=getAuth(); return (<div className='bg-white border-b px-6 py-3 flex justify-between items-center'><div><h1 className='text-lg font-semibold'>{title}</h1><p className='text-sm text-gray-500'>Welcome, {a?.fullName} ({a?.role})</p></div><button onClick={logout} className='bg-black text-white px-4 py-2 rounded-xl hover:bg-gray-800'>Logout</button></div>);}
