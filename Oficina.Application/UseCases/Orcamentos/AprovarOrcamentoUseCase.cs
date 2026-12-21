using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Application.UseCases.Orcamentos.Dtos;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Orcamentos;

public sealed class AprovarOrcamentoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    IColaboradorResponsavelOrcamento colaboradorResponsavel,
    TimeProvider timeProvider) : IAprovarOrcamentoUseCase
{
    public async Task<OrcamentoRespostaOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return null;

        // Colunas "timestamp without time zone": grava o horário UTC sem Kind.
        var dataAprovacao = timeProvider.GetUtcNow().DateTime;
        ordemServico.AprovarOrcamento(dataAprovacao);

        var idColaborador = await colaboradorResponsavel.ObterAsync(idOs, cancellationToken);
        await ordemServicoRepository.AlterarStatusAsync(ordemServico, idColaborador, dataAprovacao, cancellationToken);

        return OrcamentoRespostaOutput.De(ordemServico);
    }
}
