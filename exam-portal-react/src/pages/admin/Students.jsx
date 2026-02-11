import React,{useEffect,useState} from 'react';
import AdminLayout from '../../layouts/AdminLayout';
import { adminApi } from '../../api/adminApi';

export default function Students(){
  const [classes,setClasses]=useState([]);
  const [rows,setRows]=useState([]);
  const [form,setForm]=useState({fullName:'',email:'',password:'Student@123',classId:''});
  const [loading,setLoading]=useState(true);
  const [err,setErr]=useState('');
  const [msg,setMsg]=useState('');

  const load=async()=>{setLoading(true); setErr(''); try{const c=await adminApi.getClasses(); setClasses(c.data); const classId=c.data?.[0]?.classId; setForm(f=>({...f,classId:String(classId||'')})); const res=await adminApi.getStudents(); setRows(res.data);}catch(e){setErr(e.response?.data?.message||'Failed');}finally{setLoading(false);} };
  useEffect(()=>{load();},[]);

  const create=async()=>{setErr(''); setMsg(''); try{await adminApi.createStudent({...form,classId:Number(form.classId)}); setForm(f=>({...f,fullName:'',email:''})); setMsg('Student created'); load();}catch(e){setErr(e.response?.data?.message||'Create failed');}}

  return (
    <AdminLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6'>
        <h2 className='text-2xl font-bold'>Students</h2>
        <p className='text-gray-600 mt-1'>Create student accounts.</p>
        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
        {msg && <div className='bg-green-100 text-green-700 p-3 rounded-xl mt-4'>{msg}</div>}

        <div className='mt-4 grid grid-cols-1 md:grid-cols-5 gap-3'>
          <input className='border p-3 rounded-xl' placeholder='Full name' value={form.fullName} onChange={e=>setForm({...form,fullName:e.target.value})}/>
          <input className='border p-3 rounded-xl' placeholder='Email' value={form.email} onChange={e=>setForm({...form,email:e.target.value})}/>
          <select className='border p-3 rounded-xl' value={form.classId} onChange={e=>setForm({...form,classId:e.target.value})}>
            {classes.map(c=>(<option key={c.classId} value={c.classId}>{c.className}</option>))}
          </select>
          <input className='border p-3 rounded-xl' placeholder='Password' value={form.password} onChange={e=>setForm({...form,password:e.target.value})}/>
          <button onClick={create} className='bg-black text-white px-5 py-3 rounded-xl hover:bg-gray-800'>Create</button>
        </div>
      </div>

      <div className='mt-6 bg-white border rounded-2xl shadow-sm p-6 overflow-auto'>
        {loading? <p>Loading...</p> : rows.length===0 ? <p className='text-gray-500'>No students.</p> : (
          <table className='w-full text-sm'>
            <thead><tr className='text-left border-b'><th className='p-3'>Name</th><th className='p-3'>Email</th><th className='p-3'>ClassId</th></tr></thead>
            <tbody>
              {rows.map(r=>(
                <tr key={r.userId} className='border-b'>
                  <td className='p-3 font-medium'>{r.fullName}</td>
                  <td className='p-3'>{r.email}</td>
                  <td className='p-3'>{r.classId??'-'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </AdminLayout>
  );
}
