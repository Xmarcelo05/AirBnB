using Microsoft.Extensions.DependencyInjection;
using Aplicacion.ReservasFt.Comandos;
namespace Aplicacion;

public static class InyeccionDeDependencia{
public static void AgregarAplicacion(this IServiceCollection servicios)
{
    servicios.AddScoped<IReservar, Reservar>();
}
}
