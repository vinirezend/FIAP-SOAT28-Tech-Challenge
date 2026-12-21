using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class ListarOrdemServicoPorVeiculoUseCase(IOrdemServicoRepository ordemServicoRepository) : IListarOrdemServicoPorVeiculoUseCase
{
    public async Task<IReadOnlyList<OrdemServicoOutput>> ExecutarAsync(int idVeiculo, CancellationToken cancellationToken = default)
    {
        var ordensServico = await ordemServicoRepository.ObterPorVeiculoAsync(idVeiculo, cancellationToken);
        return [.. ordensServico.Select(OrdemServicoOutput.De)];
    }
}
