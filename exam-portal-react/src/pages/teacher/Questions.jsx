import React, { useEffect, useState } from 'react';
import TeacherLayout from '../../layouts/TeacherLayout';
import { teacherApi } from '../../api/teacherApi';
import { lookupApi } from '../../api/lookupApi';

export default function Questions() {
  const [rows, setRows] = useState([]);
  const [loading, setLoading] = useState(true);

  const [classes, setClasses] = useState([]);
  const [subjects, setSubjects] = useState([]);
  const [topics, setTopics] = useState([]);

  const [err, setErr] = useState('');
  const [msg, setMsg] = useState('');

  const [form, setForm] = useState({
    classId: '',
    subjectId: '',
    topicId: '',
    questionText: '',
    optionA: '',
    optionB: '',
    optionC: '',
    optionD: '',
    correctOption: 'A',
    difficulty: 'Easy',
    marks: 1
  });

  const loadQuestions = async () => {
    setLoading(true);
    setErr('');
    try {
      const res = await teacherApi.getQuestions();
      setRows(res.data);
    } catch (e) {
      setErr(e.response?.data?.message || 'Failed');
    } finally {
      setLoading(false);
    }
  };

  const loadTopics = async (subjectId) => {
    const res = await lookupApi.getTopics(subjectId);
    setTopics(res.data);

    if (res.data.length > 0) {
      const firstTopicId = res.data[0].topicId;
      setForm((p) => ({ ...p, topicId: String(firstTopicId) }));
    } else {
      setForm((p) => ({ ...p, topicId: '' }));
    }
  };

  const loadSubjects = async (classId) => {
    const res = await lookupApi.getSubjects(classId);
    setSubjects(res.data);

    if (res.data.length > 0) {
      const firstSubjectId = res.data[0].subjectId;
      setForm((p) => ({ ...p, subjectId: String(firstSubjectId) }));
      await loadTopics(firstSubjectId);
    } else {
      setTopics([]);
      setForm((p) => ({ ...p, subjectId: '', topicId: '' }));
    }
  };

  const loadClasses = async () => {
    const res = await lookupApi.getClasses();
    setClasses(res.data);

    if (res.data.length > 0) {
      const firstClassId = res.data[0].classId;
      setForm((p) => ({ ...p, classId: String(firstClassId) }));
      await loadSubjects(firstClassId);
    }
  };

  useEffect(() => {
    loadClasses();
    loadQuestions();
  }, []);

  const create = async () => {
    setErr('');
    setMsg('');

    if (!form.classId || !form.subjectId || !form.topicId) {
      setErr('Please select Class, Subject and Topic');
      return;
    }

    try {
      await teacherApi.createQuestion({
        ...form,
        classId: Number(form.classId),
        subjectId: Number(form.subjectId),
        topicId: Number(form.topicId),
        marks: Number(form.marks)
      });

      setMsg('Question added');
      setForm((p) => ({
        ...p,
        questionText: '',
        optionA: '',
        optionB: '',
        optionC: '',
        optionD: ''
      }));

      loadQuestions();
    } catch (e) {
      setErr(e.response?.data?.message || 'Create failed');
    }
  };

  const del = async (id) => {
    if (!confirm('Delete question?')) return;

    setErr('');
    setMsg('');

    try {
      await teacherApi.deleteQuestion(id);
      setMsg('Deleted');
      loadQuestions();
    } catch (e) {
      setErr(e.response?.data?.message || 'Delete failed');
    }
  };

  return (
    <TeacherLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6'>
        <h2 className='text-2xl font-bold'>Question Bank</h2>
        <p className='text-gray-600 mt-1'>Select Class → Subject → Topic, then add MCQ.</p>

        {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
        {msg && <div className='bg-green-100 text-green-700 p-3 rounded-xl mt-4'>{msg}</div>}

        <div className='mt-4 grid grid-cols-1 md:grid-cols-3 gap-3'>
          <select
            className='border p-3 rounded-xl'
            value={form.classId}
            onChange={async (e) => {
              const classId = e.target.value;
              setForm((p) => ({ ...p, classId }));
              await loadSubjects(classId);
            }}
          >
            {classes.map((c) => (
              <option key={c.classId} value={c.classId}>
                {c.className}
              </option>
            ))}
          </select>

          <select
            className='border p-3 rounded-xl'
            value={form.subjectId}
            onChange={async (e) => {
              const subjectId = e.target.value;
              setForm((p) => ({ ...p, subjectId }));
              await loadTopics(subjectId);
            }}
          >
            {subjects.map((s) => (
              <option key={s.subjectId} value={s.subjectId}>
                {s.subjectName}
              </option>
            ))}
          </select>

          <select
            className='border p-3 rounded-xl'
            value={form.topicId}
            onChange={(e) => setForm((p) => ({ ...p, topicId: e.target.value }))}
          >
            {topics.map((t) => (
              <option key={t.topicId} value={t.topicId}>
                {t.topicName}
              </option>
            ))}
          </select>
        </div>

        <div className='mt-4 grid grid-cols-1 md:grid-cols-2 gap-3'>
          <input className='border p-3 rounded-xl' placeholder='Question' value={form.questionText} onChange={e=>setForm({...form,questionText:e.target.value})}/>
          <div className='grid grid-cols-2 gap-3'>
            <input className='border p-3 rounded-xl' placeholder='Option A' value={form.optionA} onChange={e=>setForm({...form,optionA:e.target.value})}/>
            <input className='border p-3 rounded-xl' placeholder='Option B' value={form.optionB} onChange={e=>setForm({...form,optionB:e.target.value})}/>
            <input className='border p-3 rounded-xl' placeholder='Option C' value={form.optionC} onChange={e=>setForm({...form,optionC:e.target.value})}/>
            <input className='border p-3 rounded-xl' placeholder='Option D' value={form.optionD} onChange={e=>setForm({...form,optionD:e.target.value})}/>
          </div>
          <div className='flex gap-3'>
            <select className='border p-3 rounded-xl' value={form.correctOption} onChange={e=>setForm({...form,correctOption:e.target.value})}>
              <option value='A'>Correct: A</option><option value='B'>Correct: B</option><option value='C'>Correct: C</option><option value='D'>Correct: D</option>
            </select>
            <select className='border p-3 rounded-xl' value={form.difficulty} onChange={e=>setForm({...form,difficulty:e.target.value})}>
              <option>Easy</option><option>Medium</option><option>Hard</option>
            </select>
            <input className='border p-3 rounded-xl w-24' type='number' value={form.marks} onChange={e=>setForm({...form,marks:e.target.value})}/>
          </div>
          <button onClick={create} className='bg-black text-white rounded-xl px-4 py-3 hover:bg-gray-800'>Add Question</button>
        </div>
      </div>

      <div className='mt-6 bg-white border rounded-2xl shadow-sm p-6 overflow-auto'>
        {loading? <p>Loading...</p> : rows.length===0 ? <p className='text-gray-500'>No questions.</p> : (
          <table className='w-full text-sm'>
            <thead><tr className='text-left border-b'><th className='p-3'>ID</th><th className='p-3'>Question</th><th className='p-3'>Marks</th><th className='p-3'>Action</th></tr></thead>
            <tbody>
              {rows.map(r=>(
                <tr key={r.questionId} className='border-b'>
                  <td className='p-3'>#{r.questionId}</td>
                  <td className='p-3 font-medium'>{r.questionText}</td>
                  <td className='p-3'>{r.marks}</td>
                  <td className='p-3'><button onClick={()=>del(r.questionId)} className='px-4 py-2 rounded-xl border hover:bg-gray-50'>Delete</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </TeacherLayout>
  );
}
