import React,{useEffect,useState} from 'react';
import AdminLayout from '../../layouts/AdminLayout';
import { adminApi } from '../../api/adminApi';

export default function Topics(){
  const [classes,setClasses]=useState([]);
  const [subjects,setSubjects]=useState([]);
  const [rows,setRows]=useState([]);
  const [form,setForm]=useState({classId:'',subjectId:'',topicName:''});
  const [loading,setLoading]=useState(true);
  const [err,setErr]=useState('');
  const [msg,setMsg]=useState('');

  const load=async()=>{setLoading(true); setErr(''); try{
    const c=await adminApi.getClasses(); setClasses(c.data);
    const classId=c.data?.[0]?.classId;
    const s=await adminApi.getSubjects(classId); setSubjects(s.data);
    const subjectId=s.data?.[0]?.subjectId;
    const t=await adminApi.getTopics(subjectId); setRows(t.data);
    setForm({classId:String(classId||''),subjectId:String(subjectId||''),topicName:''});
  }catch(e){setErr(e.response?.data?.message||'Failed');}finally{setLoading(false);} };
  useEffect(()=>{load();},[]);

  const onClass=async(classId)=>{setErr(''); try{const s=await adminApi.getSubjects(classId); setSubjects(s.data); const subjectId=s.data?.[0]?.subjectId; setForm(f=>({...f,classId:String(classId),subjectId:String(subjectId||'')})); if(subjectId){const t=await adminApi.getTopics(subjectId); setRows(t.data);}else setRows([]);}catch(e){setErr(e.response?.data?.message||'Failed');}}
  const onSubject=async(subjectId)=>{setErr(''); try{const t=await adminApi.getTopics(subjectId); setRows(t.data);}catch(e){setErr(e.response?.data?.message||'Failed');}}

  const create=async()=>{setErr(''); setMsg(''); try{await adminApi.createTopic({subjectId:Number(form.subjectId),topicName:form.topicName}); setForm(f=>({...f,topicName:''})); setMsg('Topic added'); onSubject(form.subjectId);}catch(e){setErr(e.response?.data?.message||'Create failed');}}

  return (
    <AdminLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6'>
        <h2 className='text-2xl font-bold'>Topics</h2>
        <p className='text-gray-600 mt-1'>Topics are subject-wise.</p>
        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
        {msg && <div className='bg-green-100 text-green-700 p-3 rounded-xl mt-4'>{msg}</div>}

        <div className='mt-4 grid grid-cols-1 md:grid-cols-4 gap-3'>
          <select className='border p-3 rounded-xl' value={form.classId} onChange={e=>onClass(e.target.value)}>
            {classes.map(c=>(<option key={c.classId} value={c.classId}>{c.className}</option>))}
          </select>
          <select className='border p-3 rounded-xl' value={form.subjectId} onChange={e=>{setForm({...form,subjectId:e.target.value}); onSubject(e.target.value);}}>
            {subjects.map(s=>(<option key={s.subjectId} value={s.subjectId}>{s.subjectName}</option>))}
          </select>
          <input className='border p-3 rounded-xl' placeholder='Topic name (e.g. Algebra)' value={form.topicName} onChange={e=>setForm({...form,topicName:e.target.value})}/>
          <button onClick={create} className='bg-black text-white px-5 py-3 rounded-xl hover:bg-gray-800'>Add</button>
        </div>
      </div>

      <div className='mt-6 bg-white border rounded-2xl shadow-sm p-6 overflow-auto'>
        {loading? <p>Loading...</p> : rows.length===0 ? <p className='text-gray-500'>No topics.</p> : (
          <table className='w-full text-sm'>
            <thead><tr className='text-left border-b'><th className='p-3'>ID</th><th className='p-3'>Topic</th><th className='p-3'>SubjectId</th></tr></thead>
            <tbody>
              {rows.map(r=>(
                <tr key={r.topicId} className='border-b'>
                  <td className='p-3'>#{r.topicId}</td>
                  <td className='p-3 font-medium'>{r.topicName}</td>
                  <td className='p-3'>{r.subjectId}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </AdminLayout>
  );
}
