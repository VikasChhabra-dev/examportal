import React,{useEffect,useState} from 'react';
import StudentLayout from '../../layouts/StudentLayout';
import { studentApi } from '../../api/studentApi';

export default function PublishedExams(){
  const [exams,setExams]=useState([]);
  const [loading,setLoading]=useState(true);
  const [err,setErr]=useState('');
  const [msg,setMsg]=useState('');

  const load=async()=>{
    setLoading(true);
    setErr('');
    try{const res=await studentApi.getPublishedExams(); setExams(res.data);}catch(e){setErr(e.response?.data?.message||'Failed');}finally{setLoading(false);} 
  };

  useEffect(()=>{load();},[]);

  const start=async(examId)=>{
    setErr('');
    setMsg('');
    try{
      const res=await studentApi.startExam(examId);
      const attemptId=res.data.attemptId;
      setMsg(res.data.isResumed?'Resuming your attempt...':'Starting exam...');
      setTimeout(()=>{window.location.href=`/student/attempt/${examId}/${attemptId}`;},700);
    }catch(e){setErr(e.response?.data?.message||'Start failed');}
  };

  return (
    <StudentLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6'>
        <h2 className='text-2xl font-bold'>Published Exams</h2>
        <p className='text-gray-600 mt-1'>Click Start to begin (or resume).</p>
        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
        {msg && <div className='bg-green-100 text-green-700 p-3 rounded-xl mt-4'>{msg}</div>}
      </div>

      <div className='mt-6 grid grid-cols-1 md:grid-cols-2 gap-4'>
        {loading? <p>Loading...</p> : exams.map(e=> (
          <div key={e.examId} className='bg-white border rounded-2xl shadow-sm p-6'>
            <h3 className='text-lg font-bold'>{e.examTitle}</h3>
            <p className='text-sm text-gray-600 mt-2'>Duration: {e.durationMinutes} mins | Marks: {e.totalMarks}</p>
            <button onClick={()=>start(e.examId)} className='mt-4 bg-black text-white px-5 py-3 rounded-xl hover:bg-gray-800'>Start</button>
          </div>
        ))}
        {!loading && exams.length===0 && <p className='text-gray-500'>No published exams.</p>}
      </div>
    </StudentLayout>
  );
}
