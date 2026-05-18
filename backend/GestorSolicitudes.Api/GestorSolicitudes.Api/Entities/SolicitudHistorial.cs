using GestorSolicitudes.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestorSolicitudes.Api.Entities;

public class SolicitudHistorial
{
    public int Id { get; set; }

    public int SolicitudId { get; set; }

    public Solicitud Solicitud { get; set; } = null!;

    public EstadoSolicitud EstadoAnterior { get; set; }

    public EstadoSolicitud EstadoNuevo { get; set; }

    [MaxLength(50)]
    public string Usuario { get; set; } = string.Empty;

    public DateTime FechaCambio { get; set; } = DateTime.UtcNow;

    [MaxLength(250)]
    public string? Comentario { get; set; }
}