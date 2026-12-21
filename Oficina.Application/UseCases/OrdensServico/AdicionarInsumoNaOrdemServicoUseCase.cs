using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class AdicionarInsumoNaOrdemServicoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    IInsumoRepository insumoRepository) : IAdicionarInsumoNaOrdemServicoUseCase
{
    public async Task<OrdemServicoInsumoOutput?> ExecutarAsync(int idOs, int idInsumo, int quantidade, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return null;

        ordemServico.ValidarAlteracaoItens();

        var insumo = await insumoRepository.ObterPorIdAsync(idInsumo, cancellationToken);
        if (insumo is null || !insumo.Ativo)
            throw new InvalidOperationException("Insumo não encontrado ou inativo.");

        await insumoRepository.AdicionarReservaAsync(idInsumo, quantidade, cancellationToken);

        var item = OrdemServicoInsumo.Criar(idOs, idInsumo, quantidade, insumo.ValorUnitario);
        item = await ordemServicoRepository.AdicionarInsumoAsync(item, cancellationToken);

        return OrdemServicoInsumoOutput.De(item);
    }
}
