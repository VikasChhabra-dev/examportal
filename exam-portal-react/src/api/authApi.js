import axiosClient from './axiosClient';
export const authApi={ login:(p)=>axiosClient.post('/auth/login',p) };
