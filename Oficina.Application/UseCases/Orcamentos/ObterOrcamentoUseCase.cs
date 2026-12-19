using Oficina.Application.UseCases.Orcamentos.Dtos;
using Oficina.Application.UseCases.Orcamentos.Interfaces;

namespace Oficina.Application.UseCases.Orcamentos;

/// <summary>
/// Consulta o orçamento da OS, com cliente, veículo, itens e total.
/// </summary>
public sealed class ObterOrcamentoUseCase(IMontadorOrcamento montador) : IObterOrcamentoUseCase
{
    public Task<OrcamentoOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default) =>
        montador.MontarAsync(idOs, cancellationToken);
}
