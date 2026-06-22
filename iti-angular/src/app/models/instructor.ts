export interface Instructor { id:number;name?:string;degree?:string;salary?:number;departmentId?:number;departmentName?:string; }
export type InstructorForm=Omit<Instructor,'id'|'departmentName'>;
