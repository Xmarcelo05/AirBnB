using Dominio.Abstracciones;
using Dominio.Departamentos;

namespace Aplicacion.DepartamentosFt.Queries;
public interface IObtenerPorId
{
    Task<Resultado <DepartamentoDTO>> EjecutarAsync(Guid id, CancellationToken cancellationToken= default);
}
public class ObtenerPorid(IRepositorioDepartamentos repositorioDepartamentos) : IObtenerPorId
{
    public async Task<Resultado <DepartamentoDTO>> EjecutarAsync(Guid id, CancellationToken cancellationToken= default)
    {
        var departamento = await repositorioDepartamentos.ObtenerPorIdAsync(id, cancellationToken);
        if (departamento is null)
            return Resultado.Fallo<DepartamentoDTO>(ErroresDepartamento.NoEncontrado);
        var dto= DepartamentoDTO.Mapear(departamento);
        return dto;
    }
}
public record DepartamentoDTO
{
    private DepartamentoDTO(Guid id, string nombre, decimal precio)
    {
        Id=id;
        Nombre=nombre;
        Precio=precio;
    }
    public string Nombre { get; private init; }

    public Guid Id { get; private init; }

    public Decimal Precio { get; private init; }
    public static DepartamentoDTO Mapear(Departamento departamento)
    {
        return new DepartamentoDTO(departamento.Id, departamento.Nombre.Valor, departamento.Precio.Monto); 
    }
}
