import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface Participante { participanteId?: number; nombre: string; apellido: string; email?: string; telefono?: string; }

@Component({
  selector: 'app-participantes',
  templateUrl: './participantes.component.html'
})
export class ParticipantesComponent implements OnInit {
  participantes: Participante[] = [];
  modelo: Participante = { nombre: '', apellido: '' };
  api = '/api/participantes';

  constructor(private http: HttpClient) {}

  ngOnInit(): void { this.listar(); }

  listar() { this.http.get<Participante[]>(this.api).subscribe(data => this.participantes = data); }

  guardar() {
    if (this.modelo.participanteId) {
      this.http.put(`${this.api}/${this.modelo.participanteId}`, this.modelo).subscribe(() => { this.listar(); this.modelo = { nombre: '', apellido: '' }; });
    } else {
      this.http.post(this.api, this.modelo).subscribe(() => { this.listar(); this.modelo = { nombre: '', apellido: '' }; });
    }
  }

  editar(p: Participante) { this.modelo = { ...p }; }

  eliminar(id?: number) {
    if (!id) return;
    if (!confirm('Eliminar participante?')) return;
    this.http.delete(`${this.api}/${id}`).subscribe(() => this.listar());
  }
}
