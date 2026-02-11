import React,{useEffect,useState} from 'react';
import StudentLayout from '../../layouts/StudentLayout';
import { studentApi } from '../../api/studentApi';

export default function MyResults(){
  const [rows,setRows]=useState([]);
  const [loading,setLoading]=useState(true);
  const [err,setErr]=useState('');

  useEffect(()=>{(async()=>{setLoading(true); setErr(''); try{const res=await studentApi.myResults(); setRows(res.data);}catch(e){setErr(e.response?.data?.message||'Failed');}finally{setLoading(false);} })();},[]);

  return (
    <StudentLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6'>
        <h2 className='text-2xl font-bold'>My Results</h2>
        <p className='text-gray-600 mt-1'>Your submitted exams.</p>
        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
      </div>

      <div className='mt-6 bg-white border rounded-2xl shadow-sm p-6 overflow-auto'>
        {loading? <p>Loading...</p> : rows.length===0 ? <p className='text-gray-500'>No results yet.</p> : (
          <table className='w-full text-sm'>
            <thead><tr className='text-left border-b'><th className='p-3'>Exam</th><th className='p-3'>Score</th><th className='p-3'>Total</th><th className='p-3'>%</th><th className='p-3'>Start</th><th className='p-3'>End</th></tr></thead>
            <tbody>
              {rows.map(r=>{
                const pct=r.totalMarks?Math.round((r.score/r.totalMarks)*100):0;
                return (
                  <tr key={r.attemptId} className='border-b'>
                    <td className='p-3 font-medium'>{r.examTitle}</td>
                    <td className='p-3 font-bold'>{r.score}</td>
                    <td className='p-3'>{r.totalMarks}</td>
                    <td className='p-3 font-semibold'>{pct}%</td>
                    <td className='p-3'>{new Date(r.startTimeUtc).toLocaleString()}</td>
                    <td className='p-3'>{r.endTimeUtc?new Date(r.endTimeUtc).toLocaleString():'-'}</td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        )}
      </div>
    </StudentLayout>
  );
}
