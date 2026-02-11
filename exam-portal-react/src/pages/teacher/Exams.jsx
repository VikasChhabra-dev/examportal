import React,{useEffect,useState} from 'react';
import TeacherLayout from '../../layouts/TeacherLayout';
import { teacherApi } from '../../api/teacherApi';
import { lookupApi } from '../../api/lookupApi';

export default function Exams(){
  const [rows,setRows]=useState([]);
  const [loading,setLoading]=useState(true);
  const [err,setErr]=useState('');
  const [msg,setMsg]=useState('');

  const [classes,setClasses]=useState([]);
  const [subjects,setSubjects]=useState([]);
  const [topics,setTopics]=useState([]);

  const [form,setForm]=useState({
    classId:'',
    subjectId:'',
    examTitle:'',
    durationMinutes:30,
    totalMarks:50,
    topicIds:[]
  });

  const load=async()=>{
    setLoading(true);
    setErr('');
    try{const res=await teacherApi.getExams(); setRows(res.data);}catch(e){setErr(e.response?.data?.message||'Failed');}finally{setLoading(false);} 
  };

  const loadTopics=async(subjectId)=>{
    const res=await lookupApi.getTopics(subjectId);
    setTopics(res.data);
    setForm(p=>({...p, topicIds:[]}));
  };

  const loadSubjects=async(classId)=>{
    const res=await lookupApi.getSubjects(classId);
    setSubjects(res.data);

    if(res.data.length>0){
      const first=res.data[0].subjectId;
      setForm(p=>({...p, subjectId:String(first), topicIds:[]}));
      await loadTopics(first);
    } else {
      setTopics([]);
      setForm(p=>({...p, subjectId:'', topicIds:[]}));
    }
  };

  const loadClasses=async()=>{
    const res=await lookupApi.getClasses();
    setClasses(res.data);

    if(res.data.length>0){
      const first=res.data[0].classId;
      setForm(p=>({...p, classId:String(first)}));
      await loadSubjects(first);
    }
  };

  useEffect(()=>{load(); loadClasses();},[]);

  const create=async()=>{
    setErr('');
    setMsg('');

    if(!form.classId || !form.subjectId){
      setErr('Please select Class and Subject');
      return;
    }

    try{
      await teacherApi.createExam({
        ...form,
        classId:Number(form.classId),
        subjectId:Number(form.subjectId),
        durationMinutes:Number(form.durationMinutes),
        totalMarks:Number(form.totalMarks),
        topicIds: form.topicIds.map(Number)
      });
      setMsg('Exam created');
      setForm(p=>({...p, examTitle:'', topicIds:[]}));
      load();
    }catch(e){setErr(e.response?.data?.message||'Create failed');}
  }

  const publish=async(id)=>{setErr(''); setMsg(''); try{await teacherApi.publishExam(id); setMsg('Published'); load();}catch(e){setErr(e.response?.data?.message||'Publish failed');}}

  return (
    <TeacherLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6'>
        <h2 className='text-2xl font-bold'>Exams</h2>
        <p className='text-gray-600 mt-1'>Create exam with Class → Subject → Topics.</p>
        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
        {msg && <div className='bg-green-100 text-green-700 p-3 rounded-xl mt-4'>{msg}</div>}

        <div className='mt-4 grid grid-cols-1 md:grid-cols-6 gap-3'>
          <select className='border p-3 rounded-xl' value={form.classId} onChange={async(e)=>{const classId=e.target.value; setForm(p=>({...p,classId})); await loadSubjects(classId);}}>
            {classes.map(c=>(<option key={c.classId} value={c.classId}>{c.className}</option>))}
          </select>

          <select className='border p-3 rounded-xl' value={form.subjectId} onChange={async(e)=>{const subjectId=e.target.value; setForm(p=>({...p,subjectId})); await loadTopics(subjectId);}}>
            {subjects.map(s=>(<option key={s.subjectId} value={s.subjectId}>{s.subjectName}</option>))}
          </select>

          <input className='border p-3 rounded-xl md:col-span-2' placeholder='Exam Title' value={form.examTitle} onChange={e=>setForm({...form,examTitle:e.target.value})}/>
          <input className='border p-3 rounded-xl' placeholder='Duration' type='number' value={form.durationMinutes} onChange={e=>setForm({...form,durationMinutes:e.target.value})}/>
          <input className='border p-3 rounded-xl' placeholder='Total Marks' type='number' value={form.totalMarks} onChange={e=>setForm({...form,totalMarks:e.target.value})}/>
        </div>

        <div className='mt-4 bg-gray-50 border rounded-2xl p-4'>
          <h4 className='font-bold mb-2'>Select Topics (Multiple)</h4>
          <div className='grid grid-cols-1 md:grid-cols-3 gap-2'>
            {topics.map(t=>{
              const checked=form.topicIds.includes(String(t.topicId));
              return (
                <label key={t.topicId} className='flex items-center gap-2 bg-white border rounded-xl p-3 cursor-pointer'>
                  <input type='checkbox' checked={checked} onChange={(e)=>{
                    const id=String(t.topicId);
                    if(e.target.checked){ setForm(p=>({...p, topicIds:[...p.topicIds, id]})); }
                    else { setForm(p=>({...p, topicIds:p.topicIds.filter(x=>x!==id)})); }
                  }} />
                  <span className='font-medium'>{t.topicName}</span>
                </label>
              );
            })}
          </div>
          {topics.length===0 && <p className='text-gray-500 text-sm'>No topics available.</p>}
        </div>

        <button onClick={create} className='mt-4 bg-black text-white rounded-xl px-6 py-3 hover:bg-gray-800'>Create Exam</button>
      </div>

      <div className='mt-6 bg-white border rounded-2xl shadow-sm p-6 overflow-auto'>
        {loading? <p>Loading...</p> : rows.length===0 ? <p className='text-gray-500'>No exams.</p> : (
          <table className='w-full text-sm'>
            <thead><tr className='text-left border-b'><th className='p-3'>ID</th><th className='p-3'>Title</th><th className='p-3'>Duration</th><th className='p-3'>Marks</th><th className='p-3'>Status</th><th className='p-3'>Action</th></tr></thead>
            <tbody>
              {rows.map(r=>(
                <tr key={r.examId} className='border-b'>
                  <td className='p-3'>#{r.examId}</td>
                  <td className='p-3 font-medium'>{r.examTitle}</td>
                  <td className='p-3'>{r.durationMinutes} min</td>
                  <td className='p-3'>{r.totalMarks}</td>
                  <td className='p-3 font-semibold'>{r.status}</td>
                  <td className='p-3'>
                    {r.status==='Draft' ? <button onClick={()=>publish(r.examId)} className='bg-black text-white px-4 py-2 rounded-xl hover:bg-gray-800'>Publish</button> : <span className='text-gray-500'>-</span>}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </TeacherLayout>
  );
}
