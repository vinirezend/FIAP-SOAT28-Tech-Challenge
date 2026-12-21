using Oficina.Application.DTOs;

namespace Oficina.Application.UseCases.Orcamentos.Interfaces;

public interface IEnviarOrcamentoUseCase
{
    /// <summary>
    /// Envia o orçamento por e-mail ao cliente, com botões (links assinados) para aprovar ou recusar.
    /// Exige a OS em Aguardando aprovação.
    /// </summary>
    /// <returns>O link enviado ao cliente, ou <c>null</c> se a OS não existir.</returns>
    Task<LinkAssinadoOutput?> ExecutarAsync(int idOs, int? minutosValidade, CancellationToken cancellationToken = default);
}
