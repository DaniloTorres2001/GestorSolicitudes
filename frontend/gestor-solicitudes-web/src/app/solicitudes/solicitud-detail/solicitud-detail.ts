import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { SolicitudService } from '../../core/services/solicitud.service';
import {
  EstadoSolicitud,
  SolicitudDetalle
} from '../../core/models/solicitud.model';
import { NotificationService } from '../../core/services/notification.service';
import { formatDate, formatDateTime } from '../../core/helpers/date.helper';

@Component({
  selector: 'app-solicitud-detail',
  imports: [FormsModule, RouterLink],
  templateUrl: './solicitud-detail.html',
  styleUrl: './solicitud-detail.scss'
})
export class SolicitudDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private solicitudService = inject(SolicitudService);
  private notification = inject(NotificationService);
  formatDate = formatDate;
  formatDateTime = formatDateTime;

  solicitud?: SolicitudDetalle;
  loading = false;
  savingEstado = false;
  errorMessage = '';

  estados: EstadoSolicitud[] = [
    'Nueva',
    'EnProceso',
    'EnEspera',
    'Cerrada',
    'Cancelada'
  ];

  estadoNuevo: EstadoSolicitud = 'EnProceso';
  comentario = '';

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.loadSolicitud(id);
  }

  loadSolicitud(id: number): void {
    this.loading = true;

    this.solicitudService.getById(id).subscribe({
      next: response => {
        this.solicitud = response;
        this.estadoNuevo = response.estado as EstadoSolicitud;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'No se pudo cargar la solicitud.';
        this.loading = false;
      }
    });
  }

  cambiarEstado(): void {
    if (!this.solicitud) return;

    if (this.estadoNuevo === 'Cerrada' && !this.comentario.trim()) {
      this.notification.error('Debe ingresar un comentario para cerrar la solicitud.');
      return;
    }

    this.savingEstado = true;
    this.errorMessage = '';

    this.solicitudService.cambiarEstado(this.solicitud.id, {
      estadoNuevo: this.estadoNuevo,
      comentario: this.comentario || undefined
    }).subscribe({
      next: response => {
        this.solicitud = response;
        this.comentario = '';
        this.savingEstado = false;
        this.notification.success('Estado actualizado correctamente.');
      },
      error: error => {
        this.notification.error(error.error || 'No se pudo cambiar el estado.');
        this.savingEstado = false;
      }
    });
  }
}