using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class AlterarQuantidadeInsumoDaOrdemServicoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    IInsumoRepository insumoRepository) : IAlterarQuantidadeInsumoDaOrdemServicoUseCase
{
    public async Task<OrdemServicoInsumoOutput?> ExecutarAsync(int idOs, int idOsInsumo, int quantidade, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return null;

        ordemServico.ValidarAlteracaoItens();

        var itens = await ordemServicoRepository.ObterInsumosAsync(idOs, cancellationToken);
        var item = itens.FirstOrDefault(i => i.IdOsInsumo == idOsInsumo);
        if (item is null)
            return null;

        var quantidadeAnterior = item.Quantidade;

        var insumo = await insumoRepository.ObterPorIdAsync(item.IdInsumo, cancellationToken);
        if (insumo is null || !insumo.Ativo)
            throw new InvalidOperationException("Insumo não encontrado ou inativo.");

        var delta = quantidade - quantidadeAnterior;
        if (delta > 0)
            await insumoRepository.AdicionarReservaAsync(item.IdInsumo, delta, cancellationToken);
        else if (delta < 0)
            await insumoRepository.RetirarReservaAsync(item.IdInsumo, -delta, cancellationToken);

        item.AtualizarQuantidade(quantidade);
        item.AtualizarValorCobrado(insumo.ValorUnitario);

        await ordemServicoRepository.AtualizarQuantidadeInsumoAsync(item, cancellationToken);

        return OrdemServicoInsumoOutput.De(item);
    }
}
