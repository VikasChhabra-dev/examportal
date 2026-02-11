import axiosClient from './axiosClient';
export const adminApi={getClasses:()=>axiosClient.get('/admin/classes'),createClass:(p)=>axiosClient.post('/admin/classes',p),deleteClass:(id)=>axiosClient.delete(`/admin/classes/${id}`),
getSubjects:(classId)=>axiosClient.get('/admin/subjects',{params:{classId}}),createSubject:(p)=>axiosClient.post('/admin/subjects',p),
getTopics:(subjectId)=>axiosClient.get('/admin/topics',{params:{subjectId}}),createTopic:(p)=>axiosClient.post('/admin/topics',p),
getTeachers:()=>axiosClient.get('/admin/teachers'),createTeacher:(p)=>axiosClient.post('/admin/teachers',p),
getStudents:()=>axiosClient.get('/admin/students'),createStudent:(p)=>axiosClient.post('/admin/students',p)};
