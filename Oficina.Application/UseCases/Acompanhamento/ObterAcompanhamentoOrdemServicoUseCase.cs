using Oficina.Application.UseCases.Acompanhamento.Dtos;
using Oficina.Application.UseCases.Acompanhamento.Interfaces;

namespace Oficina.Application.UseCases.Acompanhamento;

/// <summary>
/// Consulta o andamento da OS (pela oficina ou pelo cliente, via link assinado).
/// </summary>
public sealed class ObterAcompanhamentoOrdemServicoUseCase(IMontadorAcompanhamentoOrdemServico montador) : IObterAcompanhamentoOrdemServicoUseCase
{
    public Task<AcompanhamentoOrdemServicoOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default) =>
        montador.MontarAsync(idOs, cancellationToken);
}
