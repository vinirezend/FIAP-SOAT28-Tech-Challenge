using Oficina.Application.UseCases.Colaboradores.Dtos;

namespace Oficina.Application.UseCases.Colaboradores.Interfaces;

public interface IListarColaboradoresUseCase
{
    Task<IReadOnlyList<ColaboradorOutput>> ExecutarAsync(CancellationToken cancellationToken = default);
}
