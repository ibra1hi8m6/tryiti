export interface Student { id:number;firstName?:string;lastName?:string;fullName:string;address?:string;age?:number;departmentId?:number;departmentName?:string;supervisorId?:number; }
export type StudentForm=Omit<Student,'id'|'fullName'|'departmentName'>;
