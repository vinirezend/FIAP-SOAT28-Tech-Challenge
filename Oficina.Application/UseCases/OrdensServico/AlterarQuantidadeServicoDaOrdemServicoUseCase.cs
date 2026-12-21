using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class AlterarQuantidadeServicoDaOrdemServicoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    IServicoRepository servicoRepository) : IAlterarQuantidadeServicoDaOrdemServicoUseCase
{
    public async Task<OrdemServicoServicoOutput?> ExecutarAsync(int idOs, int idOsServico, int quantidade, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return null;

        ordemServico.ValidarAlteracaoItens();

        var itens = await ordemServicoRepository.ObterServicosAsync(idOs, cancellationToken);
        var item = itens.FirstOrDefault(i => i.IdOsServico == idOsServico);
        if (item is null)
            return null;

        var servico = await servicoRepository.ObterPorIdAsync(item.IdServico, cancellationToken);
        if (servico is null || !servico.Ativo)
            throw new InvalidOperationException("Serviço não encontrado ou inativo.");

        item.AtualizarQuantidade(quantidade);
        item.AtualizarValorCobrado(servico.ValorEstipulado);

        await ordemServicoRepository.AtualizarQuantidadeServicoAsync(item, cancellationToken);

        return OrdemServicoServicoOutput.De(item);
    }
}
