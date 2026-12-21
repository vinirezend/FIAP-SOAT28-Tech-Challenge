using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class ListarServicosDaOrdemServicoUseCase(IOrdemServicoRepository ordemServicoRepository) : IListarServicosDaOrdemServicoUseCase
{
    public async Task<IReadOnlyList<OrdemServicoServicoOutput>?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default)
    {
        if (await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken) is null)
            return null;

        var itens = await ordemServicoRepository.ObterServicosAsync(idOs, cancellationToken);
        return [.. itens.Select(OrdemServicoServicoOutput.De)];
    }
}
