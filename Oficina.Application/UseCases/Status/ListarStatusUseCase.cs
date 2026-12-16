using Oficina.Application.UseCases.StatusOS.Dtos;
using Oficina.Application.UseCases.StatusOS.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.StatusOS;

public sealed class ListarStatusUseCase(IStatusRepository statusRepository) : IListarStatusUseCase
{
    public async Task<IReadOnlyList<StatusOutput>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var status = await statusRepository.ObterTodosAsync(cancellationToken);
        return status.Select(StatusOutput.De).ToList();
    }
}
