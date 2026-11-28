using Oficina.Application.DTOs;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.Interfaces.Services;
using Oficina.Application.Templates;
using Oficina.Application.UseCases.Acompanhamento.Dtos;

namespace Oficina.Infrastructure.Resources;

/// <summary>
/// Envia os e-mails ao cliente com link assinado. Conhece os templates e as rotas da API liberadas pelo link.
/// </summary>
public sealed class NotificadorCliente(IEnvioLinkAssinadoService envioLinkAssinadoService) : INotificadorCliente
{
    public static string CaminhoAcompanhamento(int idOs) => $"/api/acompanhamento-ordem-servico/{idOs}/cliente";

    public Task<LinkAssinadoDTO> EnviarAcompanhamentoAsync(AcompanhamentoOrdemServicoOutput acompanhamento, int? minutosValidade, CancellationToken cancellationToken = default) =>
        envioLinkAssinadoService.EnviarAsync(new EnvioLinkAssinadoDTO
        {
            Caminho = CaminhoAcompanhamento(acompanhamento.IdOs),
            EmailDestinatario = acompanhamento.ClienteEmail,
            Assunto = TemplatesEmail.AcompanhamentoOrdemServicoAssunto,
            Template = NomesTemplate.AcompanhamentoOrdemServico.Email,
            Parametros = new Dictionary<string, string>
            {
                ["nome"] = acompanhamento.ClienteNome,
                ["idOs"] = acompanhamento.IdOs.ToString(),
                ["veiculo"] = $"{acompanhamento.Marca} {acompanhamento.Modelo} ({acompanhamento.Placa})",
                ["status"] = acompanhamento.Status is { } status
                    ? TemplatesAcompanhamentoOrdemServico.NomeStatus(status)
                    : "Sem status"
            },
            MinutosValidade = minutosValidade
        }, cancellationToken);
}
