using Oficina.Application.DTOs;
using Oficina.Application.UseCases.Acompanhamento.Dtos;
using Oficina.Application.UseCases.Orcamentos.Dtos;

namespace Oficina.Application.Interfaces.Resources;

/// <summary>
/// Porta para avisar o cliente por e-mail. A implementação (Infrastructure) decide template, assunto,
/// placeholders e qual endpoint o link assinado libera; os casos de uso só dizem o que enviar.
/// </summary>
public interface INotificadorCliente
{
    /// <summary>
    /// Envia ao cliente o link assinado da página de acompanhamento da OS.
    /// </summary>
    Task<LinkAssinadoOutput> EnviarAcompanhamentoAsync(AcompanhamentoOrdemServicoOutput acompanhamento, int? minutosValidade, CancellationToken cancellationToken = default);

    /// <summary>
    /// Envia ao cliente o orçamento por e-mail, com os links assinados de aprovar e recusar.
    /// </summary>
    Task<LinkAssinadoOutput> EnviarOrcamentoAsync(OrcamentoOutput orcamento, int? minutosValidade, CancellationToken cancellationToken = default);
}
