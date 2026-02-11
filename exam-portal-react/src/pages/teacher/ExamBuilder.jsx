import React,{useEffect,useMemo,useState} from 'react';
import TeacherLayout from '../../layouts/TeacherLayout';
import { teacherApi } from '../../api/teacherApi';

export default function ExamBuilder(){
  const [exams,setExams]=useState([]);
  const [selectedExam,setSelectedExam]=useState('');

  const [topics,setTopics]=useState([]);
  const [selectedTopicIds,setSelectedTopicIds]=useState([]);

  const [questions,setQuestions]=useState([]);
  const [examQuestions,setExamQuestions]=useState([]);

  const [loading,setLoading]=useState(false);
  const [err,setErr]=useState('');
  const [msg,setMsg]=useState('');

  const loadExams=async()=>{
    const res=await teacherApi.getExams();
    setExams(res.data.filter(x=>x.status==='Draft'));
  };

  const loadExamData=async(examId)=>{
    setLoading(true);
    setErr('');
    try{
      const [allQ, examQ, examT] = await Promise.all([
        teacherApi.getQuestions(),
        teacherApi.getExamQuestions(examId),
        teacherApi.getExamTopics(examId)
      ]);

      setQuestions(allQ.data);
      setExamQuestions(examQ.data);
      setTopics(examT.data);

      setSelectedTopicIds(examT.data.map(t=>String(t.topicId)));

    }catch(e){setErr(e.response?.data?.message||'Failed');}
    finally{setLoading(false);} 
  };

  useEffect(()=>{loadExams();},[]);
  useEffect(()=>{ if(selectedExam) loadExamData(selectedExam); },[selectedExam]);

  const inExam = useMemo(()=> new Set(examQuestions.map(x=>x.questionId)),[examQuestions]);

  const filteredQuestions = useMemo(()=>{
    if(selectedTopicIds.length===0) return [];
    return questions.filter(q=> selectedTopicIds.includes(String(q.topicId)) );
  },[questions, selectedTopicIds]);

  const add=async(qid)=>{
    setErr(''); setMsg('');
    try{await teacherApi.addQuestionToExam(selectedExam,{questionId:qid}); setMsg('Added'); loadExamData(selectedExam);}catch(e){setErr(e.response?.data?.message||'Failed');}
  };
  const remove=async(qid)=>{
    setErr(''); setMsg('');
    try{await teacherApi.removeQuestionFromExam(selectedExam,{questionId:qid}); setMsg('Removed'); loadExamData(selectedExam);}catch(e){setErr(e.response?.data?.message||'Failed');}
  };

  return (
    <TeacherLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6'>
        <h2 className='text-2xl font-bold'>Exam Builder</h2>
        <p className='text-gray-600 mt-1'>Select a Draft exam, choose topics, then add/remove questions.</p>

        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
        {msg && <div className='bg-green-100 text-green-700 p-3 rounded-xl mt-4'>{msg}</div>}

        <div className='mt-4 flex flex-col md:flex-row gap-3 md:items-center'>
          <select className='border p-3 rounded-xl w-full md:w-[520px]' value={selectedExam} onChange={e=>setSelectedExam(e.target.value)}>
            <option value=''>Select Draft Exam</option>
            {exams.map(e=>(<option key={e.examId} value={e.examId}>#{e.examId} - {e.examTitle}</option>))}
          </select>
          <button onClick={loadExams} className='px-5 py-3 rounded-xl border hover:bg-gray-50'>Refresh</button>
        </div>

        {!!selectedExam && (
          <div className='mt-5 bg-gray-50 border rounded-2xl p-4'>
            <div className='flex items-center justify-between gap-3 flex-wrap'>
              <h4 className='font-bold'>Filter by Topics (Multiple)</h4>
              <div className='flex gap-2'>
                <button className='px-4 py-2 rounded-xl border hover:bg-white' onClick={()=>setSelectedTopicIds(topics.map(t=>String(t.topicId)))}>Select All</button>
                <button className='px-4 py-2 rounded-xl border hover:bg-white' onClick={()=>setSelectedTopicIds([])}>Clear</button>
              </div>
            </div>

            <div className='mt-3 grid grid-cols-1 md:grid-cols-3 gap-2'>
              {topics.map(t=>{
                const checked = selectedTopicIds.includes(String(t.topicId));
                return (
                  <label key={t.topicId} className='flex items-center gap-2 bg-white border rounded-xl p-3 cursor-pointer'>
                    <input type='checkbox' checked={checked} onChange={(e)=>{
                      const id=String(t.topicId);
                      if(e.target.checked) setSelectedTopicIds(p=>[...p,id]);
                      else setSelectedTopicIds(p=>p.filter(x=>x!==id));
                    }} />
                    <span className='font-medium'>{t.topicName}</span>
                  </label>
                );
              })}
            </div>

            {topics.length===0 && (
              <p className='text-gray-600 text-sm mt-2'>No topics linked to this exam. Go to Exams page and select topics while creating exam.</p>
            )}
          </div>
        )}
      </div>

      {!selectedExam ? (
        <div className='mt-6 text-gray-600'>Select a draft exam to build it.</div>
      ) : (
        <div className='mt-6 grid grid-cols-1 lg:grid-cols-2 gap-4'>
          <div className='bg-white border rounded-2xl shadow-sm p-6'>
            <h3 className='text-lg font-bold'>Questions (Filtered)</h3>
            <p className='text-sm text-gray-600 mt-1'>Only showing questions from selected topics.</p>
            <div className='mt-4 space-y-3 max-h-[520px] overflow-auto'>
              {loading? <p>Loading...</p> : filteredQuestions.length===0 ? (
                <p className='text-gray-500'>No questions for selected topics.</p>
              ) : filteredQuestions.map(q=>{
                const added=inExam.has(q.questionId);
                return (
                  <div key={q.questionId} className='border rounded-xl p-4'>
                    <div className='flex justify-between gap-3'>
                      <div>
                        <p className='font-semibold'>#{q.questionId} {q.questionText}</p>
                        <p className='text-xs text-gray-500 mt-1'>Marks: {q.marks} | TopicId: {q.topicId}</p>
                      </div>
                      {added ? <span className='text-sm font-bold text-green-600'>Added</span> : (
                        <button onClick={()=>add(q.questionId)} className='bg-black text-white px-4 py-2 rounded-xl hover:bg-gray-800'>Add</button>
                      )}
                    </div>
                  </div>
                );
              })}
            </div>
          </div>

          <div className='bg-white border rounded-2xl shadow-sm p-6'>
            <h3 className='text-lg font-bold'>Exam Questions</h3>
            <p className='text-sm text-gray-600 mt-1'>Click Remove to exclude.</p>
            <div className='mt-4 space-y-3 max-h-[520px] overflow-auto'>
              {loading? <p>Loading...</p> : examQuestions.length===0 ? <p className='text-gray-500'>No questions added yet.</p> : examQuestions.map(q=> (
                <div key={q.questionId} className='border rounded-xl p-4'>
                  <div className='flex justify-between gap-3'>
                    <div>
                      <p className='font-semibold'>#{q.questionId} {q.questionText}</p>
                      <p className='text-xs text-gray-500 mt-1'>Marks: {q.marks} | Difficulty: {q.difficulty}</p>
                    </div>
                    <button onClick={()=>remove(q.questionId)} className='px-4 py-2 rounded-xl border hover:bg-gray-50'>Remove</button>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}
    </TeacherLayout>
  );
}
