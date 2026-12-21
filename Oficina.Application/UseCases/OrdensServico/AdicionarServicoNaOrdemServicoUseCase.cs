using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class AdicionarServicoNaOrdemServicoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    IServicoRepository servicoRepository) : IAdicionarServicoNaOrdemServicoUseCase
{
    public async Task<OrdemServicoServicoOutput?> ExecutarAsync(int idOs, int idServico, int quantidade, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return null;

        ordemServico.ValidarAlteracaoItens();

        var servico = await servicoRepository.ObterPorIdAsync(idServico, cancellationToken);
        if (servico is null || !servico.Ativo)
            throw new InvalidOperationException("Serviço não encontrado ou inativo.");

        var item = OrdemServicoServico.Criar(idOs, idServico, quantidade, servico.ValorEstipulado);
        item = await ordemServicoRepository.AdicionarServicoAsync(item, cancellationToken);

        return OrdemServicoServicoOutput.De(item);
    }
}
