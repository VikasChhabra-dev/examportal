import axiosClient from './axiosClient';
export const studentApi={getPublishedExams:()=>axiosClient.get('/student/exams/published'),startExam:(examId)=>axiosClient.post(`/student/exams/${examId}/start`),getExamDetails:(examId)=>axiosClient.get(`/student/exams/${examId}/details`),getExamQuestions:(examId)=>axiosClient.get(`/student/exams/${examId}/questions`),
getAttemptProgress:(attemptId)=>axiosClient.get(`/student/attempts/${attemptId}/progress`),saveAttemptProgress:(attemptId,p)=>axiosClient.put(`/student/attempts/${attemptId}/progress`,p),
submitExam:(p)=>axiosClient.post('/student/exams/submit',p),myResults:()=>axiosClient.get('/student/exams/my-results')};
