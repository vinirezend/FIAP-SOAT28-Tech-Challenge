using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Orcamentos;

public sealed class ColaboradorResponsavelOrcamento(IOrdemServicoRepository ordemServicoRepository) : IColaboradorResponsavelOrcamento
{
    public async Task<int> ObterAsync(int idOs, CancellationToken cancellationToken = default)
    {
        var historico = await ordemServicoRepository.ObterHistoricoStatusAsync(idOs, cancellationToken);
        return historico.LastOrDefault(h => h.Status == StatusOs.AguardandoAprovacao)?.IdColaborador
            ?? throw new InvalidOperationException("Histórico da OS não possui registro de Aguardando aprovação.");
    }
}
