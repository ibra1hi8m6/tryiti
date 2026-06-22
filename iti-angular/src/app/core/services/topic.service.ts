import{Injectable}from'@angular/core';import{HttpClient}from'@angular/common/http';import{environment}from'../../../environments/environment';import{Topic}from'../../models/topic';import{CrudService}from'./crud.service';
@Injectable({providedIn:'root'})export class TopicService extends CrudService<Topic,{name:string}>{constructor(http:HttpClient){super(http,`${environment.apiUrl}/topics`)}}
