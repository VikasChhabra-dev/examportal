import axiosClient from './axiosClient';
export const teacherApi = {
  getExams: () => axiosClient.get("/teacher/exams"),
  createExam: (payload) => axiosClient.post("/teacher/exams", payload),
  publishExam: (id) => axiosClient.post(`/teacher/exams/${id}/publish`),

  getQuestions: () => axiosClient.get("/teacher/questions"),
  createQuestion: (payload) => axiosClient.post("/teacher/questions", payload),
  deleteQuestion: (id) => axiosClient.delete(`/teacher/questions/${id}`),

  getExamQuestions: (examId) => axiosClient.get(`/teacher/exams/${examId}/questions`),
  getExamTopics: (examId) => axiosClient.get(`/teacher/exams/${examId}/topics`),  // ✅ ADD THIS

  addQuestionToExam: (examId, payload) =>
    axiosClient.post(`/teacher/exams/${examId}/questions/add-question`, payload),

  removeQuestionFromExam: (examId, payload) =>
    axiosClient.post(`/teacher/exams/${examId}/questions/remove-question`, payload)
};

