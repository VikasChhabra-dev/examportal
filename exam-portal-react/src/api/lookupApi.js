import axiosClient from './axiosClient';
export const lookupApi={getClasses:()=>axiosClient.get('/lookup/classes'),getSubjects:(classId)=>axiosClient.get('/lookup/subjects',{params:{classId}}),getTopics:(subjectId)=>axiosClient.get('/lookup/topics',{params:{subjectId}})};
