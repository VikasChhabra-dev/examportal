import axios from 'axios';
import { getAuth, logout } from '../auth/authStorage';
const axiosClient=axios.create({ baseURL:'https://localhost:60370/api' });
axiosClient.interceptors.request.use(c=>{const a=getAuth(); if(a?.token) c.headers.Authorization=`Bearer ${a.token}`; return c;});
axiosClient.interceptors.response.use(r=>r,e=>{if(e.response?.status===401) logout(); return Promise.reject(e);});
export default axiosClient;
