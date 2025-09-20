import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `
    <h1>Eventos Deportivos</h1>
    <app-eventos></app-eventos>
    <hr />
    <app-participantes></app-participantes>
  `
})
export class AppComponent {}
