import React,{useState} from 'react';
import { authApi } from '../api/authApi';
import { setAuth } from '../auth/authStorage';

export default function Login(){
  const [email,setEmail]=useState('admin@demo.com');
  const [password,setPassword]=useState('Admin@123');
  const [err,setErr]=useState('');
  const [loading,setLoading]=useState(false);

  const handle=async(e)=>{
    e.preventDefault();
    setErr('');
    setLoading(true);
    try{
      const res=await authApi.login({email,password});
      setAuth(res.data);
      if(res.data.role==='Admin') window.location.href='/admin/dashboard';
      else if(res.data.role==='Teacher') window.location.href='/teacher/dashboard';
      else window.location.href='/student/dashboard';
    }catch(ex){
      setErr(ex.response?.data?.message||'Login failed');
    }finally{setLoading(false);}
  };

  return (
    <div className='min-h-screen bg-gray-100 flex items-center justify-center p-4'>
      <div className='bg-white border rounded-2xl shadow-sm p-8 w-full max-w-md'>
        <h1 className='text-2xl font-bold mb-2'>Login</h1>
        <p className='text-gray-600 mb-6'>Admin / Teacher / Student</p>
        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mb-4'>{err}</div>}
        <form onSubmit={handle} className='space-y-3'>
          <input className='w-full border p-3 rounded-xl' value={email} onChange={e=>setEmail(e.target.value)} placeholder='Email'/>
          <input className='w-full border p-3 rounded-xl' type='password' value={password} onChange={e=>setPassword(e.target.value)} placeholder='Password'/>
          <button disabled={loading} className='w-full bg-black text-white p-3 rounded-xl hover:bg-gray-800 disabled:opacity-60'>{loading?'Signing in...':'Login'}</button>
          <div className='text-xs text-gray-500 pt-2'>Demo: admin@demo.com/Admin@123 | teacher@demo.com/Teacher@123 | student@demo.com/Student@123</div>
        </form>
      </div>
    </div>
  );
}
