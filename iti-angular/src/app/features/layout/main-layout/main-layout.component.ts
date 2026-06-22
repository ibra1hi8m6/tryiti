import{Component}from'@angular/core';import{RouterOutlet}from'@angular/router';import{AuthService}from'../../../core/services/auth.service';import{NavbarComponent}from'../navbar/navbar.component';
@Component({selector:'app-main-layout',imports:[RouterOutlet,NavbarComponent],templateUrl:'./main-layout.component.html'})export class MainLayoutComponent{constructor(public auth:AuthService){}}
