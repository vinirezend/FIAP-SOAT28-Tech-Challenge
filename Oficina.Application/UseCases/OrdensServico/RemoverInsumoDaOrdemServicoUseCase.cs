using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class RemoverInsumoDaOrdemServicoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    IInsumoRepository insumoRepository) : IRemoverInsumoDaOrdemServicoUseCase
{
    public async Task<bool> ExecutarAsync(int idOs, int idOsInsumo, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return false;

        ordemServico.ValidarAlteracaoItens();

        var itens = await ordemServicoRepository.ObterInsumosAsync(idOs, cancellationToken);
        var item = itens.FirstOrDefault(i => i.IdOsInsumo == idOsInsumo);
        if (item is null)
            return false;

        await insumoRepository.RetirarReservaAsync(item.IdInsumo, item.Quantidade, cancellationToken);
        await ordemServicoRepository.RemoverInsumoAsync(item, cancellationToken);
        return true;
    }
}
