import{Component,Input}from'@angular/core';@Component({selector:'app-loading',template:'<div class="empty">{{message}}</div>'})export class LoadingComponent{@Input()message='Loading…'}
