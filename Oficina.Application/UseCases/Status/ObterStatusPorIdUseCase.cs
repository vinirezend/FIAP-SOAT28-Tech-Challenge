using Oficina.Application.UseCases.StatusOS.Dtos;
using Oficina.Application.UseCases.StatusOS.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.StatusOS;

public sealed class ObterStatusPorIdUseCase(IStatusRepository statusRepository) : IObterStatusPorIdUseCase
{
    public async Task<StatusOutput?> ExecutarAsync(int idStatus, CancellationToken cancellationToken = default)
    {
        var status = await statusRepository.ObterPorIdAsync(idStatus, cancellationToken);
        return status is null ? null : StatusOutput.De(status);
    }
}
