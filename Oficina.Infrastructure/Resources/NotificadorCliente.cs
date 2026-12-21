using Oficina.Application.DTOs;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.Interfaces.Services;
using Oficina.Application.Templates;
using Oficina.Application.UseCases.Acompanhamento.Dtos;
using Oficina.Application.UseCases.Orcamentos.Dtos;

namespace Oficina.Infrastructure.Resources;

/// <summary>
/// Envia os e-mails ao cliente com link assinado. Conhece os templates e as rotas da API liberadas pelo link.
/// </summary>
public sealed class NotificadorCliente(IEnvioLinkAssinadoService envioLinkAssinadoService) : INotificadorCliente
{
    public static string CaminhoAcompanhamento(int idOs) => $"/api/acompanhamento-ordem-servico/{idOs}/cliente";
    public static string CaminhoAprovarOrcamento(int idOs) => $"/api/orcamento/{idOs}/aprovar";
    public static string CaminhoRecusarOrcamento(int idOs) => $"/api/orcamento/{idOs}/recusar";

    public Task<LinkAssinadoOutput> EnviarAcompanhamentoAsync(AcompanhamentoOrdemServicoOutput acompanhamento, int? minutosValidade, CancellationToken cancellationToken = default) =>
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

    public Task<LinkAssinadoOutput> EnviarOrcamentoAsync(OrcamentoOutput orcamento, int? minutosValidade, CancellationToken cancellationToken = default) =>
        envioLinkAssinadoService.EnviarAsync(new EnvioLinkAssinadoDTO
        {
            EmailDestinatario = orcamento.ClienteEmail,
            Assunto = TemplatesEmail.OrcamentoAssunto,
            Template = NomesTemplate.Orcamento.Email,
            Parametros = new Dictionary<string, string>
            {
                ["nome"] = orcamento.ClienteNome,
                ["idOs"] = orcamento.IdOs.ToString(),
                ["veiculo"] = $"{orcamento.Marca} {orcamento.Modelo} ({orcamento.Placa})",
                ["valorTotal"] = TemplatesOrcamento.FormatarMoeda(orcamento.ValorTotal)
            },
            ParametrosHtml = new Dictionary<string, string>
            {
                ["itens"] = TemplatesOrcamento.GerarLinhasItens(orcamento)
            },
            LinksAssinados = new Dictionary<string, string>
            {
                ["aprovar"] = CaminhoAprovarOrcamento(orcamento.IdOs),
                ["recusar"] = CaminhoRecusarOrcamento(orcamento.IdOs)
            },
            MinutosValidade = minutosValidade
        }, cancellationToken);
}
