using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class ObterHistoricoStatusOrdemServicoUseCase(IOrdemServicoRepository ordemServicoRepository) : IObterHistoricoStatusOrdemServicoUseCase
{
    public async Task<IReadOnlyList<OrdemServicoStatusOutput>?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default)
    {
        if (await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken) is null)
            return null;

        var historico = await ordemServicoRepository.ObterHistoricoStatusAsync(idOs, cancellationToken);
        return [.. historico.Select(OrdemServicoStatusOutput.De)];
    }
}
