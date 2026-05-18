import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { SolicitudService } from '../../core/services/solicitud.service';
import { AuthService } from '../../core/services/auth.service';
import {
  EstadoSolicitud,
  PrioridadSolicitud,
  Solicitud,
  SolicitudQuery
} from '../../core/models/solicitud.model';
import { formatDate } from '../../core/helpers/date.helper';

@Component({
  selector: 'app-solicitud-list',
  imports: [RouterLink, FormsModule],
  templateUrl: './solicitud-list.html',
  styleUrl: './solicitud-list.scss'
})
export class SolicitudList implements OnInit {
  private solicitudService = inject(SolicitudService);
  private authService = inject(AuthService);
  formatDate = formatDate;

  solicitudes: Solicitud[] = [];

  loading = false;
  totalItems = 0;
  totalPages = 0;

  estados: EstadoSolicitud[] = [
    'Nueva',
    'EnProceso',
    'EnEspera',
    'Cerrada',
    'Cancelada'
  ];

  prioridades: PrioridadSolicitud[] = [
    'Baja',
    'Media',
    'Alta',
    'Critica'
  ];

  query: SolicitudQuery = {
    page: 1,
    pageSize: 10,
    estado: '',
    prioridad: '',
    texto: ''
  };

  ngOnInit(): void {
    this.loadSolicitudes();
  }

  loadSolicitudes(): void {
    this.loading = true;

    this.solicitudService.getAll(this.query).subscribe({
      next: response => {
        this.solicitudes = response.items;
        this.totalItems = response.totalItems;
        this.totalPages = response.totalPages;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  buscar(): void {
    this.query.page = 1;
    this.loadSolicitudes();
  }

  limpiarFiltros(): void {
    this.query = {
      page: 1,
      pageSize: 10,
      estado: '',
      prioridad: '',
      texto: ''
    };

    this.loadSolicitudes();
  }

  paginaAnterior(): void {
    if (this.puedeIrAnterior()) {
      this.query.page = (this.query.page ?? 1) - 1;
      this.loadSolicitudes();
    }
  }

  siguientePagina(): void {
    if (this.puedeIrSiguiente()) {
      this.query.page = (this.query.page ?? 1) + 1;
      this.loadSolicitudes();
    }
  }

  puedeIrAnterior(): boolean {
    return (this.query.page ?? 1) > 1;
  }

  puedeIrSiguiente(): boolean {
    return (this.query.page ?? 1) < this.totalPages;
  }

  isAdmin(): boolean {
    return this.authService.isAdmin();
  }
}