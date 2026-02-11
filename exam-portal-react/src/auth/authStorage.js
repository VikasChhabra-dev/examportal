const KEY='exam_portal_auth';
export const setAuth=(a)=>localStorage.setItem(KEY,JSON.stringify(a));
export const getAuth=()=>{const r=localStorage.getItem(KEY); if(!r) return null; try{return JSON.parse(r);}catch{return null;}};
export const clearAuth=()=>localStorage.removeItem(KEY);
export const logout=()=>{clearAuth(); window.location.href='/login';};
