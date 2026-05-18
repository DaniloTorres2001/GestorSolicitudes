import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import {
  PagedResult,
  Solicitud,
  SolicitudCreate,
  SolicitudDetalle,
  SolicitudEstadoUpdate,
  SolicitudQuery,
  SolicitudUpdate
} from '../models/solicitud.model';

@Injectable({
  providedIn: 'root'
})
export class SolicitudService {
  private readonly apiUrl = `${environment.apiUrl}/solicitudes`;

  constructor(private http: HttpClient) {}

  getAll(query: SolicitudQuery) {
    let params = new HttpParams()
      .set('page', query.page?.toString() || '1')
      .set('pageSize', query.pageSize?.toString() || '10');

    if (query.estado) {
      params = params.set('estado', query.estado);
    }

    if (query.prioridad) {
      params = params.set('prioridad', query.prioridad);
    }

    if (query.texto) {
      params = params.set('texto', query.texto);
    }

    return this.http.get<PagedResult<Solicitud>>(this.apiUrl, { params });
  }

  getById(id: number) {
    return this.http.get<SolicitudDetalle>(`${this.apiUrl}/${id}`);
  }

  create(data: SolicitudCreate) {
    return this.http.post<Solicitud>(this.apiUrl, data);
  }

  update(id: number, data: SolicitudUpdate) {
    return this.http.put<Solicitud>(`${this.apiUrl}/${id}`, data);
  }

  cambiarEstado(id: number, data: SolicitudEstadoUpdate) {
    return this.http.patch<SolicitudDetalle>(`${this.apiUrl}/${id}/estado`, data);
  }
}