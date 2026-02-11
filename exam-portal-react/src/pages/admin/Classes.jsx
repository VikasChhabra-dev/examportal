import React,{useEffect,useState} from 'react';
import AdminLayout from '../../layouts/AdminLayout';
import { adminApi } from '../../api/adminApi';

export default function Classes(){
  const [rows,setRows]=useState([]);
  const [name,setName]=useState('');
  const [loading,setLoading]=useState(true);
  const [err,setErr]=useState('');
  const [msg,setMsg]=useState('');

  const load=async()=>{setLoading(true); setErr(''); try{const res=await adminApi.getClasses(); setRows(res.data);}catch(e){setErr(e.response?.data?.message||'Failed');}finally{setLoading(false);} };
  useEffect(()=>{load();},[]);

  const create=async()=>{setErr(''); setMsg(''); try{await adminApi.createClass({className:name}); setName(''); setMsg('Class added'); load();}catch(e){setErr(e.response?.data?.message||'Create failed');}}
  const del=async(id)=>{if(!confirm('Delete class?')) return; setErr(''); setMsg(''); try{await adminApi.deleteClass(id); setMsg('Deleted'); load();}catch(e){setErr(e.response?.data?.message||'Delete failed');}}

  return (
    <AdminLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6'>
        <h2 className='text-2xl font-bold'>Classes</h2>
        <p className='text-gray-600 mt-1'>Add and manage classes.</p>
        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
        {msg && <div className='bg-green-100 text-green-700 p-3 rounded-xl mt-4'>{msg}</div>}

        <div className='mt-4 flex gap-3'>
          <input className='border p-3 rounded-xl flex-1' placeholder='Class name (e.g. Class 10)' value={name} onChange={e=>setName(e.target.value)} />
          <button onClick={create} className='bg-black text-white px-5 py-3 rounded-xl hover:bg-gray-800'>Add</button>
        </div>
      </div>

      <div className='mt-6 bg-white border rounded-2xl shadow-sm p-6 overflow-auto'>
        {loading? <p>Loading...</p> : rows.length===0 ? <p className='text-gray-500'>No classes.</p> : (
          <table className='w-full text-sm'>
            <thead><tr className='text-left border-b'><th className='p-3'>ID</th><th className='p-3'>Name</th><th className='p-3'>Action</th></tr></thead>
            <tbody>
              {rows.map(r=>(
                <tr key={r.classId} className='border-b'>
                  <td className='p-3'>#{r.classId}</td>
                  <td className='p-3 font-medium'>{r.className}</td>
                  <td className='p-3'><button onClick={()=>del(r.classId)} className='px-4 py-2 rounded-xl border hover:bg-gray-50'>Delete</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </AdminLayout>
  );
}
