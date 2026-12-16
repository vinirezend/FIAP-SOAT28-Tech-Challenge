using Oficina.Application.UseCases.StatusOS.Dtos;

namespace Oficina.Application.UseCases.StatusOS.Interfaces;

public interface IListarStatusUseCase
{
    Task<IReadOnlyList<StatusOutput>> ExecutarAsync(CancellationToken cancellationToken = default);
}
