using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Application.UseCases.Orcamentos.Dtos;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Orcamentos;

public sealed class RecusarOrcamentoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    IInsumoRepository insumoRepository,
    IColaboradorResponsavelOrcamento colaboradorResponsavel,
    TimeProvider timeProvider) : IRecusarOrcamentoUseCase
{
    public async Task<OrcamentoRespostaOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return null;

        // Colunas "timestamp without time zone": grava o horário UTC sem Kind.
        var dataRecusa = timeProvider.GetUtcNow().DateTime;
        ordemServico.RecusarOrcamento(dataRecusa);

        var idColaborador = await colaboradorResponsavel.ObterAsync(idOs, cancellationToken);

        // O cliente recusou: libera no estoque a quantidade que estava reservada para os insumos da OS.
        var insumos = await ordemServicoRepository.ObterInsumosAsync(idOs, cancellationToken);
        foreach (var item in insumos)
            await insumoRepository.RetirarReservaAsync(item.IdInsumo, item.Quantidade, cancellationToken);

        await ordemServicoRepository.AlterarStatusAsync(ordemServico, idColaborador, dataRecusa, cancellationToken);

        return OrcamentoRespostaOutput.De(ordemServico);
    }
}
