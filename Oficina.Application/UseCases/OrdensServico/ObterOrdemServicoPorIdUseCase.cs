using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class ObterOrdemServicoPorIdUseCase(IOrdemServicoRepository ordemServicoRepository) : IObterOrdemServicoPorIdUseCase
{
    public async Task<OrdemServicoOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default) =>
        await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken) is { } ordemServico
            ? OrdemServicoOutput.De(ordemServico)
            : null;
}
