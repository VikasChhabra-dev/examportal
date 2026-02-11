import React,{useEffect,useState} from 'react';
import TeacherLayout from '../../layouts/TeacherLayout';
import { teacherApi } from '../../api/teacherApi';

export default function Results(){
  const [exams,setExams]=useState([]);
  const [selected,setSelected]=useState('');
  const [rows,setRows]=useState([]);
  const [err,setErr]=useState('');

  useEffect(()=>{(async()=>{try{const res=await teacherApi.getExams(); setExams(res.data.filter(x=>x.status==='Published'));}catch{}})();},[]);

  useEffect(()=>{(async()=>{if(!selected){setRows([]);return;} setErr(''); try{const res=await teacherApi.getExamResults(selected); setRows(res.data);}catch(e){setErr(e.response?.data?.message||'Failed');}})();},[selected]);

  const exportCSV=()=>{
    if(!rows.length) return;
    const headers=['StudentName','StudentEmail','Score','TotalMarks','Percentage','StartTimeUtc','EndTimeUtc'];
    const lines=[headers.join(',')];
    rows.forEach(r=>{
      const pct=r.totalMarks?Math.round((r.score/r.totalMarks)*100):0;
      const row=[r.studentName,r.studentEmail,r.score,r.totalMarks, pct+'%', r.startTimeUtc, r.endTimeUtc];
      lines.push(row.map(x=>`"${String(x??'').replaceAll('"','""')}"`).join(','));
    });
    const blob=new Blob([lines.join('\n')],{type:'text/csv'});
    const url=URL.createObjectURL(blob);
    const a=document.createElement('a'); a.href=url; a.download=`results-exam-${selected}.csv`; a.click();
    URL.revokeObjectURL(url);
  };

  return (
    <TeacherLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6'>
        <h2 className='text-2xl font-bold'>Results</h2>
        <p className='text-gray-600 mt-1'>Select an exam to view student results.</p>
        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
        <div className='mt-4 flex flex-col md:flex-row gap-3 md:items-center'>
          <select className='border p-3 rounded-xl w-full md:w-96' value={selected} onChange={e=>setSelected(e.target.value)}>
            <option value=''>Select Published Exam</option>
            {exams.map(e=>(<option key={e.examId} value={e.examId}>#{e.examId} - {e.examTitle}</option>))}
          </select>
          {rows.length>0 && <button onClick={exportCSV} className='bg-black text-white px-5 py-3 rounded-xl hover:bg-gray-800'>Export CSV</button>}
        </div>
      </div>

      <div className='mt-6 bg-white border rounded-2xl shadow-sm p-6 overflow-auto'>
        {!selected ? <p className='text-gray-500'>Select an exam.</p> : rows.length===0 ? <p className='text-gray-500'>No attempts yet.</p> : (
          <table className='w-full text-sm'>
            <thead><tr className='text-left border-b'><th className='p-3'>Student</th><th className='p-3'>Email</th><th className='p-3'>Score</th><th className='p-3'>Total</th><th className='p-3'>%</th></tr></thead>
            <tbody>
              {rows.map(r=>{
                const pct=r.totalMarks?Math.round((r.score/r.totalMarks)*100):0;
                return (
                  <tr key={r.attemptId} className='border-b'>
                    <td className='p-3 font-medium'>{r.studentName}</td>
                    <td className='p-3'>{r.studentEmail}</td>
                    <td className='p-3 font-bold'>{r.score}</td>
                    <td className='p-3'>{r.totalMarks}</td>
                    <td className='p-3 font-semibold'>{pct}%</td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        )}
      </div>
    </TeacherLayout>
  );
}
