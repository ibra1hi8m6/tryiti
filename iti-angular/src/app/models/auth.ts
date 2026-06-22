export type Role='Admin'|'Instructor'|'Student';
export interface LoginRequest { email:string;password:string; }
export interface RegisterRequest { fullName:string;email:string;password:string;role:Role;studentId?:number|null;instructorId?:number|null; }
export interface AuthResponse { token:string;userId:string;fullName:string;email:string;role:Role;studentId?:number;instructorId?:number;expiresAt:string; }
