using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class RemoverServicoDaOrdemServicoUseCase(IOrdemServicoRepository ordemServicoRepository) : IRemoverServicoDaOrdemServicoUseCase
{
    public async Task<bool> ExecutarAsync(int idOs, int idOsServico, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return false;

        ordemServico.ValidarAlteracaoItens();

        var itens = await ordemServicoRepository.ObterServicosAsync(idOs, cancellationToken);
        var item = itens.FirstOrDefault(i => i.IdOsServico == idOsServico);
        if (item is null)
            return false;

        await ordemServicoRepository.RemoverServicoAsync(item, cancellationToken);
        return true;
    }
}
