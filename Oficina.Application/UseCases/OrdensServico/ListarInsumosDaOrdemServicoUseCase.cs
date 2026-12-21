using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class ListarInsumosDaOrdemServicoUseCase(IOrdemServicoRepository ordemServicoRepository) : IListarInsumosDaOrdemServicoUseCase
{
    public async Task<IReadOnlyList<OrdemServicoInsumoOutput>?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default)
    {
        if (await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken) is null)
            return null;

        var itens = await ordemServicoRepository.ObterInsumosAsync(idOs, cancellationToken);
        return [.. itens.Select(OrdemServicoInsumoOutput.De)];
    }
}
