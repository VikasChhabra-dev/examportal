import React,{useEffect,useState} from 'react';
import AdminLayout from '../../layouts/AdminLayout';
import { adminApi } from '../../api/adminApi';

export default function Subjects(){
  const [classes,setClasses]=useState([]);
  const [rows,setRows]=useState([]);
  const [form,setForm]=useState({classId:'',subjectName:''});
  const [loading,setLoading]=useState(true);
  const [err,setErr]=useState('');
  const [msg,setMsg]=useState('');

  const load=async()=>{setLoading(true); setErr(''); try{const c=await adminApi.getClasses(); setClasses(c.data); const classId=c.data?.[0]?.classId; const res=await adminApi.getSubjects(classId); setRows(res.data); setForm(f=>({...f,classId:String(classId||'')}));}catch(e){setErr(e.response?.data?.message||'Failed');}finally{setLoading(false);} };
  useEffect(()=>{load();},[]);

  const filter=async(classId)=>{setErr(''); try{const res=await adminApi.getSubjects(classId); setRows(res.data);}catch(e){setErr(e.response?.data?.message||'Failed');}}

  const create=async()=>{setErr(''); setMsg(''); try{await adminApi.createSubject({classId:Number(form.classId),subjectName:form.subjectName}); setForm(f=>({...f,subjectName:''})); setMsg('Subject added'); filter(form.classId);}catch(e){setErr(e.response?.data?.message||'Create failed');}}

  return (
    <AdminLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6'>
        <h2 className='text-2xl font-bold'>Subjects</h2>
        <p className='text-gray-600 mt-1'>Subjects are class-wise.</p>
        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
        {msg && <div className='bg-green-100 text-green-700 p-3 rounded-xl mt-4'>{msg}</div>}

        <div className='mt-4 grid grid-cols-1 md:grid-cols-3 gap-3'>
          <select className='border p-3 rounded-xl' value={form.classId} onChange={e=>{setForm({...form,classId:e.target.value}); filter(e.target.value);}}>
            {classes.map(c=>(<option key={c.classId} value={c.classId}>{c.className}</option>))}
          </select>
          <input className='border p-3 rounded-xl' placeholder='Subject name (e.g. Math)' value={form.subjectName} onChange={e=>setForm({...form,subjectName:e.target.value})}/>
          <button onClick={create} className='bg-black text-white px-5 py-3 rounded-xl hover:bg-gray-800'>Add</button>
        </div>
      </div>

      <div className='mt-6 bg-white border rounded-2xl shadow-sm p-6 overflow-auto'>
        {loading? <p>Loading...</p> : rows.length===0 ? <p className='text-gray-500'>No subjects.</p> : (
          <table className='w-full text-sm'>
            <thead><tr className='text-left border-b'><th className='p-3'>ID</th><th className='p-3'>Subject</th><th className='p-3'>ClassId</th></tr></thead>
            <tbody>
              {rows.map(r=>(
                <tr key={r.subjectId} className='border-b'>
                  <td className='p-3'>#{r.subjectId}</td>
                  <td className='p-3 font-medium'>{r.subjectName}</td>
                  <td className='p-3'>{r.classId}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </AdminLayout>
  );
}
