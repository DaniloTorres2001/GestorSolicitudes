using GestorSolicitudes.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestorSolicitudes.Api.Entities;

public class Usuario
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public RolUsuario Rol { get; set; }

    public bool Activo { get; set; } = true;
}