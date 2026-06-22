import{Component}from'@angular/core';import{RouterLink,RouterLinkActive}from'@angular/router';import{AuthService}from'../../../core/services/auth.service';
@Component({selector:'app-navbar',imports:[RouterLink,RouterLinkActive],templateUrl:'./navbar.component.html'})export class NavbarComponent{constructor(public auth:AuthService){}is(role:string){return this.auth.getRole()===role}}
