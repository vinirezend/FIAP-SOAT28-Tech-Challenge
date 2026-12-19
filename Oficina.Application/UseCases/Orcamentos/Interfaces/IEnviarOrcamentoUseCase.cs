using Oficina.Application.DTOs;

namespace Oficina.Application.UseCases.Orcamentos.Interfaces;

public interface IEnviarOrcamentoUseCase
{
    /// <summary>
    /// Envia o orçamento por e-mail ao cliente, com botões (links assinados) para aprovar ou recusar.
    /// Exige a OS em Aguardando aprovação.
    /// </summary>
    /// <returns>O link enviado ao cliente, ou <c>null</c> se a OS não existir.</returns>
    // TODO: LinkAssinadoDTO é o DTO antigo do EnvioLinkAssinadoService. Quando ele for migrado para use case,
    // trocar para o Output correspondente (ver pendência "Nomes de DTO" em docs/clean-architecture-use-cases.md).
    Task<LinkAssinadoDTO?> ExecutarAsync(int idOs, int? minutosValidade, CancellationToken cancellationToken = default);
}
