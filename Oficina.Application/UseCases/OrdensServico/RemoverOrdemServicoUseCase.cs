using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class RemoverOrdemServicoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    IInsumoRepository insumoRepository) : IRemoverOrdemServicoUseCase
{
    public async Task<bool> ExecutarAsync(int idOs, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return false;

        ordemServico.ValidarRemocao();

        var insumos = await ordemServicoRepository.ObterInsumosAsync(idOs, cancellationToken);
        foreach (var item in insumos)
            await insumoRepository.RetirarReservaAsync(item.IdInsumo, item.Quantidade, cancellationToken);

        await ordemServicoRepository.RemoverAsync(idOs, cancellationToken);
        return true;
    }
}
