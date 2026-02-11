import React,{useEffect,useMemo,useRef,useState} from 'react';
import { useParams } from 'react-router-dom';
import StudentLayout from '../../layouts/StudentLayout';
import { studentApi } from '../../api/studentApi';

export default function AttemptExam(){
  const { examId, attemptId } = useParams();

  const [exam,setExam]=useState(null);
  const [questions,setQuestions]=useState([]);
  const [answers,setAnswers]=useState({});
  const [secondsLeft,setSecondsLeft]=useState(null);

  const [loading,setLoading]=useState(true);
  const [err,setErr]=useState('');
  const [msg,setMsg]=useState('');
  const [isSubmitting,setIsSubmitting]=useState(false);
  const [isSubmitted,setIsSubmitted]=useState(false);

  const timerRef=useRef(null);
  const autosaveRef=useRef(null);

  const totalMarks=useMemo(()=>questions.reduce((s,q)=>s+(q.marks||0),0),[questions]);

  const stopTimer=()=>{if(timerRef.current) clearInterval(timerRef.current); timerRef.current=null;};
  const stopAuto=()=>{if(autosaveRef.current) clearInterval(autosaveRef.current); autosaveRef.current=null;};

  const format=(s)=>{if(s==null) return '--:--'; const m=Math.floor(s/60); const sec=s%60; return `${String(m).padStart(2,'0')}:${String(sec).padStart(2,'0')}`;};

  const startTimer=(secs)=>{
    setSecondsLeft(secs);
    stopTimer();
    timerRef.current=setInterval(()=>{
      setSecondsLeft(prev=>{
        if(prev==null) return prev;
        if(prev<=1){clearInterval(timerRef.current); timerRef.current=null; return 0;}
        return prev-1;
      });
    },1000);
  };

  const saveProgress=async()=>{
    if(isSubmitted||isSubmitting) return;
    if(secondsLeft==null) return;
    try{
      const payload={
        remainingSeconds: secondsLeft,
        answers: Object.keys(answers).map(qid=>({questionId:Number(qid), selectedOption:answers[qid]}))
      };
      await studentApi.saveAttemptProgress(attemptId, payload);
    }catch(e){console.log('autosave failed');}
  };

  const startAuto=()=>{
    stopAuto();
    autosaveRef.current=setInterval(()=>{saveProgress();},10000);
  };

  const load=async()=>{
    setLoading(true);
    setErr('');
    try{
      const [examRes,qRes,progressRes]=await Promise.all([
        studentApi.getExamDetails(examId),
        studentApi.getExamQuestions(examId),
        studentApi.getAttemptProgress(attemptId)
      ]);

      setExam(examRes.data);
      setQuestions(qRes.data);

      const restored={};
      (progressRes.data.answers||[]).forEach(a=>{restored[a.questionId]=a.selectedOption;});
      setAnswers(restored);

      const defaultSecs=examRes.data.durationMinutes*60;
      const savedSecs=progressRes.data.remainingSeconds;
      startTimer(savedSecs>0?savedSecs:defaultSecs);
      startAuto();
    }catch(e){setErr(e.response?.data?.message||'Failed to load');}
    finally{setLoading(false);} 
  };

  useEffect(()=>{load(); return ()=>{stopTimer(); stopAuto();};},[examId]);

  useEffect(()=>{ if(secondsLeft===0 && !isSubmitted && !isSubmitting){ handleSubmit(true);} },[secondsLeft]);

  const select=(qid,opt)=>{ if(isSubmitted) return; setAnswers(p=>({...p,[qid]:opt})); };

  const handleSubmit=async(isAuto=false)=>{
    if(isSubmitting||isSubmitted) return;
    if(!isAuto){ if(!confirm('Submit exam now?')) return; }

    setIsSubmitting(true);
    setErr('');
    setMsg('');

    try{
      await saveProgress();
      const payload={
        attemptId:Number(attemptId),
        answers:Object.keys(answers).map(qid=>({questionId:Number(qid), selectedOption:answers[qid]}))
      };
      await studentApi.submitExam(payload);
      stopTimer(); stopAuto();
      setIsSubmitted(true);
      setMsg(isAuto?'Time up! Auto-submitted.':'Exam submitted!');
      setTimeout(()=>{window.location.href='/student/my-results';},1000);
    }catch(e){setErr(e.response?.data?.message||'Submit failed');}
    finally{setIsSubmitting(false);} 
  };

  const warning=secondsLeft!=null && secondsLeft<=300 && secondsLeft>0;
  const danger=secondsLeft!=null && secondsLeft<=60 && secondsLeft>0;

  return (
    <StudentLayout>
      <div className='bg-white border rounded-2xl shadow-sm p-6 flex flex-col md:flex-row md:items-center md:justify-between gap-4'>
        <div>
          <h2 className='text-2xl font-bold'>{exam?.examTitle||'Attempt Exam'}</h2>
          <p className='text-gray-600 text-sm mt-1'>AttemptId: {attemptId} | Questions: {questions.length} | Marks: {totalMarks}</p>
        </div>
        <div className={`px-5 py-3 rounded-2xl font-bold text-xl border ${danger?'bg-red-600 text-white':warning?'bg-yellow-100 text-yellow-800':'bg-gray-50 text-gray-900'}`}>
          ⏳ {format(secondsLeft)}
          <p className='text-xs font-medium mt-1 opacity-80'>Auto-save every 10 seconds</p>
        </div>
      </div>

      {err && <div className='bg-red-100 text-red-700 p-3 rounded-xl mt-4'>{err}</div>}
      {msg && <div className='bg-green-100 text-green-700 p-3 rounded-xl mt-4'>{msg}</div>}

      <div className='mt-6 space-y-4'>
        {loading? <p>Loading...</p> : questions.map((q,i)=> (
          <div key={q.questionId} className='bg-white border rounded-2xl shadow-sm p-6'>
            <h3 className='font-bold mb-2'>Q{i+1}. {q.questionText}</h3>
            <p className='text-sm text-gray-500 mb-4'>Marks: {q.marks}</p>
            <div className='grid grid-cols-1 md:grid-cols-2 gap-3'>
              {['A','B','C','D'].map(opt=>{
                const label=opt==='A'?q.optionA:opt==='B'?q.optionB:opt==='C'?q.optionC:q.optionD;
                const selected=answers[q.questionId]===opt;
                return (
                  <button key={opt} disabled={isSubmitted} onClick={()=>select(q.questionId,opt)} className={`border p-3 rounded-xl text-left hover:bg-gray-50 ${selected?'bg-black text-white':'bg-white'} ${isSubmitted?'opacity-70 cursor-not-allowed':''}`}>
                    <span className='font-semibold'>{opt})</span> {label}
                  </button>
                );
              })}
            </div>
          </div>
        ))}

        {!loading && questions.length>0 && (
          <button disabled={isSubmitting||isSubmitted} onClick={()=>handleSubmit(false)} className={`w-full p-4 rounded-2xl font-bold ${isSubmitting||isSubmitted?'bg-gray-300 text-gray-700 cursor-not-allowed':'bg-black text-white hover:bg-gray-800'}`}>
            {isSubmitting?'Submitting...':isSubmitted?'Submitted':'Submit Exam'}
          </button>
        )}
      </div>
    </StudentLayout>
  );
}
