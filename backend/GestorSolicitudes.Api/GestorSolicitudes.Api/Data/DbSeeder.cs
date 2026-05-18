using GestorSolicitudes.Api.Entities;
using GestorSolicitudes.Api.Enums;

namespace GestorSolicitudes.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (!context.Usuarios.Any())
        {
            context.Usuarios.AddRange(
                new Usuario
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123*"),
                    Rol = RolUsuario.Administrador,
                    Activo = true
                },
                new Usuario
                {
                    Username = "operador",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Operador123*"),
                    Rol = RolUsuario.Operador,
                    Activo = true
                }
            );
        }

        if (!context.Solicitudes.Any())
        {
            context.Solicitudes.AddRange(
                new Solicitud
                {
                    Codigo = "SOL-2026-0001",
                    Titulo = "Revisión de equipo de cómputo",
                    Descripcion = "El equipo del área de ventas presenta lentitud al iniciar sesión.",
                    Area = AreaSolicitud.Sistemas,
                    Prioridad = PrioridadSolicitud.Media,
                    Estado = EstadoSolicitud.Nueva,
                    Responsable = "operador",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(3)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0002",
                    Titulo = "Mantenimiento impresora bodega",
                    Descripcion = "La impresora de bodega no imprime etiquetas completas.",
                    Area = AreaSolicitud.Bodega,
                    Prioridad = PrioridadSolicitud.Alta,
                    Estado = EstadoSolicitud.EnProceso,
                    Responsable = "operador",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(2)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0003",
                    Titulo = "Actualización antivirus estaciones ventas",
                    Descripcion = "Varias estaciones tienen firmas de antivirus desactualizadas.",
                    Area = AreaSolicitud.Sistemas,
                    Prioridad = PrioridadSolicitud.Critica,
                    Estado = EstadoSolicitud.Nueva,
                    Responsable = "operador",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(1)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0004",
                    Titulo = "Falla aire acondicionado sala reuniones",
                    Descripcion = "El equipo no enfría adecuadamente durante las reuniones.",
                    Area = AreaSolicitud.Mantenimiento,
                    Prioridad = PrioridadSolicitud.Alta,
                    Estado = EstadoSolicitud.EnEspera,
                    Responsable = "operador",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(3)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0005",
                    Titulo = "Configuración usuario nuevo RRHH",
                    Descripcion = "Crear acceso para nuevo analista de talento humano.",
                    Area = AreaSolicitud.TalentoHumano,
                    Prioridad = PrioridadSolicitud.Media,
                    Estado = EstadoSolicitud.Cerrada,
                    Responsable = "admin",
                    FechaCreacion = DateTime.UtcNow.AddDays(-4),
                    FechaVencimiento = DateTime.UtcNow.AddDays(1),
                    FechaCierre = DateTime.UtcNow.AddDays(-1)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0006",
                    Titulo = "Revisión red inalámbrica bodega",
                    Descripcion = "Existe intermitencia en la señal WiFi de la zona de despacho.",
                    Area = AreaSolicitud.Sistemas,
                    Prioridad = PrioridadSolicitud.Alta,
                    Estado = EstadoSolicitud.EnProceso,
                    Responsable = "operador",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(2)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0007",
                    Titulo = "Compra sillas ergonómicas",
                    Descripcion = "Solicitud de reemplazo de sillas por desgaste.",
                    Area = AreaSolicitud.Compras,
                    Prioridad = PrioridadSolicitud.Baja,
                    Estado = EstadoSolicitud.Nueva,
                    Responsable = "admin",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(15)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0008",
                    Titulo = "Reparación luminarias pasillo principal",
                    Descripcion = "Varias luminarias no funcionan correctamente.",
                    Area = AreaSolicitud.Mantenimiento,
                    Prioridad = PrioridadSolicitud.Media,
                    Estado = EstadoSolicitud.EnEspera,
                    Responsable = "operador",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(7)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0009",
                    Titulo = "Revisión stock insumos oficina ventas",
                    Descripcion = "Faltan suministros básicos para el equipo de ventas.",
                    Area = AreaSolicitud.Ventas,
                    Prioridad = PrioridadSolicitud.Baja,
                    Estado = EstadoSolicitud.Nueva,
                    Responsable = "operador",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(8)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0010",
                    Titulo = "Migración archivos servidor compartido",
                    Descripcion = "Se requiere reorganizar carpetas departamentales en el servidor.",
                    Area = AreaSolicitud.Sistemas,
                    Prioridad = PrioridadSolicitud.Critica,
                    Estado = EstadoSolicitud.EnProceso,
                    Responsable = "admin",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(1)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0011",
                    Titulo = "Mantenimiento montacargas",
                    Descripcion = "El montacargas presenta ruidos y vibración durante operación.",
                    Area = AreaSolicitud.Bodega,
                    Prioridad = PrioridadSolicitud.Critica,
                    Estado = EstadoSolicitud.Nueva,
                    Responsable = "operador",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(1)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0012",
                    Titulo = "Creación usuario correo corporativo",
                    Descripcion = "Alta de cuenta de correo para nuevo colaborador.",
                    Area = AreaSolicitud.TalentoHumano,
                    Prioridad = PrioridadSolicitud.Media,
                    Estado = EstadoSolicitud.Cerrada,
                    Responsable = "admin",
                    FechaCreacion = DateTime.UtcNow.AddDays(-3),
                    FechaVencimiento = DateTime.UtcNow.AddDays(2),
                    FechaCierre = DateTime.UtcNow.AddDays(-1)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0013",
                    Titulo = "Revisión UPS cuarto servidores",
                    Descripcion = "Se detectaron alertas de batería en el UPS principal.",
                    Area = AreaSolicitud.Sistemas,
                    Prioridad = PrioridadSolicitud.Critica,
                    Estado = EstadoSolicitud.EnProceso,
                    Responsable = "operador",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(1)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0014",
                    Titulo = "Cambio cerradura almacén",
                    Descripcion = "La cerradura del almacén presenta fallas mecánicas.",
                    Area = AreaSolicitud.Mantenimiento,
                    Prioridad = PrioridadSolicitud.Alta,
                    Estado = EstadoSolicitud.Nueva,
                    Responsable = "operador",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(2)
                },
                new Solicitud
                {
                    Codigo = "SOL-2026-0015",
                    Titulo = "Solicitud compra teclado ergonómico",
                    Descripcion = "Se requiere reemplazo por desgaste del teclado actual.",
                    Area = AreaSolicitud.Compras,
                    Prioridad = PrioridadSolicitud.Baja,
                    Estado = EstadoSolicitud.Nueva,
                    Responsable = "admin",
                    FechaCreacion = DateTime.UtcNow,
                    FechaVencimiento = DateTime.UtcNow.AddDays(10)
                }
            );
        }

        context.SaveChanges();
    }
}