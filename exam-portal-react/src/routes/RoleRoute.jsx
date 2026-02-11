import React from 'react';
import { Navigate } from 'react-router-dom';
import { getAuth } from '../auth/authStorage';
export default function RoleRoute({ role, children }){
 const auth=getAuth();
 if(!auth?.token) return <Navigate to='/login'/>;
 if(role && auth.role!==role){
  if(auth.role==='Admin') return <Navigate to='/admin/dashboard'/>;
  if(auth.role==='Teacher') return <Navigate to='/teacher/dashboard'/>;
  if(auth.role==='Student') return <Navigate to='/student/dashboard'/>;
 }
 return children;
}
