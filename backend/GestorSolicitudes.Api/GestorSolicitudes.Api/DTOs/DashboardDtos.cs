namespace GestorSolicitudes.Api.DTOs;

public class DashboardResumenDto
{
    public int TotalSolicitudes { get; set; }
    public int Abiertas { get; set; }
    public int Criticas { get; set; }
    public int Vencidas { get; set; }
    public int Cerradas { get; set; }
}