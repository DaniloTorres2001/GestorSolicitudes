namespace GestorSolicitudes.Api.Enums;

public enum AreaSolicitud
{
    Sistemas = 1,
    Bodega = 2,
    Compras = 3,
    Ventas = 4,
    TalentoHumano = 5,
    Mantenimiento = 6
}

public enum PrioridadSolicitud
{
    Baja = 1,
    Media = 2,
    Alta = 3,
    Critica = 4
}

public enum EstadoSolicitud
{
    Nueva = 1,
    EnProceso = 2,
    EnEspera = 3,
    Cerrada = 4,
    Cancelada = 5
}

public enum RolUsuario
{
    Administrador = 1,
    Operador = 2
}