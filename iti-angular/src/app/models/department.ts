export interface Department { id:number;name:string;description?:string;location?:string;managerId?:number;managerHireDate?:string; }
export type DepartmentForm=Omit<Department,'id'>;
