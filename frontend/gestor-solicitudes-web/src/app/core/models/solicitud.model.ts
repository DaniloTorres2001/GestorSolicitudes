export type AreaSolicitud =
    | 'Sistemas'
    | 'Bodega'
    | 'Compras'
    | 'Ventas'
    | 'TalentoHumano'
    | 'Mantenimiento';

export type PrioridadSolicitud =
    | 'Baja'
    | 'Media'
    | 'Alta'
    | 'Critica';

export type EstadoSolicitud =
    | 'Nueva'
    | 'EnProceso'
    | 'EnEspera'
    | 'Cerrada'
    | 'Cancelada';

export interface Solicitud {
    id: number;
    codigo: string;
    titulo: string;
    descripcion: string;
    area: AreaSolicitud;
    prioridad: PrioridadSolicitud;
    estado: EstadoSolicitud;
    responsable?: string;
    fechaCreacion: string;
    fechaVencimiento?: string;
    fechaCierre?: string;
    estaVencida: boolean;
}

export interface SolicitudDetalle extends Solicitud {
    historial: SolicitudHistorial[];
}

export interface SolicitudHistorial {
    id: number;
    estadoAnterior: string;
    estadoNuevo: string;
    usuario: string;
    fechaCambio: string;
    comentario?: string;
}

export interface SolicitudCreate {
    titulo: string;
    descripcion: string;
    area: AreaSolicitud;
    prioridad: PrioridadSolicitud;
    responsable?: string;
    fechaVencimiento?: string | null;
}

export interface SolicitudUpdate extends SolicitudCreate { }

export interface SolicitudEstadoUpdate {
    estadoNuevo: EstadoSolicitud;
    comentario?: string;
}
export interface SolicitudQuery {
    estado?: EstadoSolicitud | '';
    prioridad?: PrioridadSolicitud | '';
    texto?: string;
    page?: number;
    pageSize?: number;
}

export interface PagedResult<T> {
    items: T[];
    totalItems: number;
    page: number;
    pageSize: number;
    totalPages: number;
}