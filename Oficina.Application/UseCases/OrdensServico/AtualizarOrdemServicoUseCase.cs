using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class AtualizarOrdemServicoUseCase(IOrdemServicoRepository ordemServicoRepository) : IAtualizarOrdemServicoUseCase
{
    public async Task<OrdemServicoOutput?> ExecutarAsync(int idOs, int idVeiculo, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return null;

        ordemServico.AtualizarVeiculo(idVeiculo);
        await ordemServicoRepository.AtualizarAsync(ordemServico, cancellationToken);

        return OrdemServicoOutput.De(ordemServico);
    }
}
