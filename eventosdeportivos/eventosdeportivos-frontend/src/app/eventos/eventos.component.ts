import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface Evento { eventoId?: number; nombre: string; fecha: string; ubicacion?: string; descripcion?: string; }

@Component({
  selector: 'app-eventos',
  templateUrl: './eventos.component.html'
})
export class EventosComponent implements OnInit {
  eventos: Evento[] = [];
  modelo: Evento = { nombre: '', fecha: new Date().toISOString().slice(0,10) };
  api = '/api/eventos';

  constructor(private http: HttpClient) {}

  ngOnInit(): void { this.listar(); }

  listar() { this.http.get<Evento[]>(this.api).subscribe(data => this.eventos = data); }

  guardar() {
    if (this.modelo.eventoId) {
      this.http.put(`${this.api}/${this.modelo.eventoId}`, this.modelo).subscribe(() => { this.listar(); this.modelo = { nombre: '', fecha: new Date().toISOString().slice(0,10) }; });
    } else {
      this.http.post(this.api, this.modelo).subscribe(() => { this.listar(); this.modelo = { nombre: '', fecha: new Date().toISOString().slice(0,10) }; });
    }
  }

  editar(e: Evento) { this.modelo = { ...e }; }

  eliminar(id?: number) {
    if (!id) return;
    if (!confirm('Eliminar evento?')) return;
    this.http.delete(`${this.api}/${id}`).subscribe(() => this.listar());
  }
}
