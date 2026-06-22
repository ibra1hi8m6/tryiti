export interface Course { id:number;name:string;duration?:number;topicId?:number;topicName?:string; }
export type CourseForm=Omit<Course,'id'|'topicName'>;
