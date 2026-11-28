namespace Oficina.Application.UseCases.Acompanhamento;

public interface IObterAcompanhamentoOrdemServicoUseCase
{
    /// <returns>O andamento da OS, ou <c>null</c> se a OS não existir.</returns>
    Task<AcompanhamentoOrdemServicoOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default);
}

/// <summary>
/// Consulta o andamento da OS (pela oficina ou pelo cliente, via link assinado).
/// </summary>
public sealed class ObterAcompanhamentoOrdemServicoUseCase(IMontadorAcompanhamentoOrdemServico montador) : IObterAcompanhamentoOrdemServicoUseCase
{
    public Task<AcompanhamentoOrdemServicoOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default) =>
        montador.MontarAsync(idOs, cancellationToken);
}
