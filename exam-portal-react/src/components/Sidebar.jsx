import React from 'react';
import { NavLink } from 'react-router-dom';
export default function Sidebar({links}){return (<div className='w-64 bg-white border-r min-h-screen p-4'><h2 className='text-xl font-bold mb-6'>Exam Portal</h2><nav className='space-y-2'>{links.map(l=>(<NavLink key={l.to} to={l.to} className={({isActive})=>`block px-4 py-2 rounded-xl font-medium ${isActive?'bg-black text-white':'text-gray-700 hover:bg-gray-100'}`}>{l.label}</NavLink>))}</nav></div>);}
