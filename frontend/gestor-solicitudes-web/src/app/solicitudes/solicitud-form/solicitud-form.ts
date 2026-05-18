import { Component, inject, OnInit } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { SolicitudService } from '../../core/services/solicitud.service';
import {
  AreaSolicitud,
  PrioridadSolicitud,
  SolicitudCreate
} from '../../core/models/solicitud.model';
import { NotificationService } from '../../core/services/notification.service';

@Component({
  selector: 'app-solicitud-form',
  imports: [ReactiveFormsModule],
  templateUrl: './solicitud-form.html',
  styleUrl: './solicitud-form.scss'
})
export class SolicitudForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private solicitudService = inject(SolicitudService);
  private notification = inject(NotificationService);

  id?: number;
  loading = false;
  saving = false;
  errorMessage = '';

  areas: AreaSolicitud[] = [
    'Sistemas',
    'Bodega',
    'Compras',
    'Ventas',
    'TalentoHumano',
    'Mantenimiento'
  ];

  prioridades: PrioridadSolicitud[] = [
    'Baja',
    'Media',
    'Alta',
    'Critica'
  ];

  form = this.fb.group({
    titulo: ['', [Validators.required, Validators.maxLength(120)]],
    descripcion: ['', Validators.required],
    area: ['', Validators.required],
    prioridad: ['', Validators.required],
    responsable: [''],
    fechaVencimiento: ['']
  });

  get isEdit(): boolean {
    return !!this.id;
  }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');

    if (idParam) {
      this.id = Number(idParam);
      this.loadSolicitud(this.id);
    }
  }

  minFechaVencimiento = new Date().toISOString().substring(0, 10);

  loadSolicitud(id: number): void {
    this.loading = true;

    this.solicitudService.getById(id).subscribe({
      next: solicitud => {
        this.form.patchValue({
          titulo: solicitud.titulo,
          descripcion: solicitud.descripcion,
          area: solicitud.area,
          prioridad: solicitud.prioridad,
          responsable: solicitud.responsable ?? '',
          fechaVencimiento: this.formatearFechaParaInput(
            solicitud.fechaVencimiento
          )
        });

        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'No se pudo cargar la solicitud.';
        this.loading = false;
      }
    });
  }

  private formatearFechaParaInput(value?: string | Date | null): string {
    if (!value) {
      return '';
    }

    if (value instanceof Date) {
      return value.toISOString().substring(0, 10);
    }

    return value.substring(0, 10);
  }

  guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const data: SolicitudCreate = {
      titulo: this.form.value.titulo!,
      descripcion: this.form.value.descripcion!,
      area: this.form.value.area as AreaSolicitud,
      prioridad: this.form.value.prioridad as PrioridadSolicitud,
      responsable: this.form.value.responsable || undefined,
      fechaVencimiento: this.form.value.fechaVencimiento || null
    };

    this.saving = true;

    const request =
      this.isEdit && this.id
        ? this.solicitudService.update(this.id, data)
        : this.solicitudService.create(data);

    request.subscribe({
      next: () => {
        this.notification.success(
          this.isEdit
            ? 'Solicitud actualizada correctamente.'
            : 'Solicitud creada correctamente.'
        );

        this.router.navigate(['/solicitudes']);
      },
      error: error => {
        this.notification.error(error.error || 'No se pudo guardar la solicitud.');
        this.saving = false;
      }
    });
  }

  cancelar(): void {
    this.router.navigate(['/solicitudes']);
  }
}