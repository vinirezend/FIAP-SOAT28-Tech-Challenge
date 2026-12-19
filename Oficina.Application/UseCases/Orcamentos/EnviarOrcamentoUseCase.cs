using Oficina.Application.DTOs;
using Oficina.Application.Interfaces.Services;
using Oficina.Application.Templates;
using Oficina.Application.UseCases.Orcamentos.Dtos;
using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Domain.Enum;

namespace Oficina.Application.UseCases.Orcamentos;

public sealed class EnviarOrcamentoUseCase(IMontadorOrcamento montador, IEnvioLinkAssinadoService envioLinkAssinadoService) : IEnviarOrcamentoUseCase
{
    // TODO: LinkAssinadoDTO é o DTO antigo do EnvioLinkAssinadoService. Quando ele for migrado para use case,
    // trocar para o Output correspondente (ver pendência "Nomes de DTO" em docs/clean-architecture-use-cases.md).
    public async Task<LinkAssinadoDTO?> ExecutarAsync(int idOs, int? minutosValidade, CancellationToken cancellationToken = default)
    {
        var orcamento = await montador.MontarAsync(idOs, cancellationToken);
        if (orcamento is null)
            return null;

        if (orcamento.Status != StatusOs.AguardandoAprovacao)
            throw new InvalidOperationException("O orçamento só pode ser enviado com a OS em Aguardando aprovação.");

        if (string.IsNullOrWhiteSpace(orcamento.ClienteEmail))
            throw new InvalidOperationException("Cliente não possui e-mail cadastrado.");

        return await envioLinkAssinadoService.EnviarAsync(new EnvioLinkAssinadoDTO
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
                // TODO: TemplatesOrcamento.GerarLinhasItens ainda espera o OrcamentoDTO antigo. Quando os
                // Templates migrarem para Infra/Api (pendência em docs/clean-architecture-use-cases.md),
                // trocar essa conversão e passar o OrcamentoOutput direto.
                ["itens"] = TemplatesOrcamento.GerarLinhasItens(ParaOrcamentoDTO(orcamento))
            },
            // TODO: rota escrita à mão, mesma pendência do NotificadorCliente (ver seção 8 do guia de migração).
            // Deveria vir da Api (constante compartilhada ou LinkGenerator), não hardcoded aqui.
            LinksAssinados = new Dictionary<string, string>
            {
                ["aprovar"] = $"/api/orcamento/{idOs}/aprovar",
                ["recusar"] = $"/api/orcamento/{idOs}/recusar"
            },
            MinutosValidade = minutosValidade
        }, cancellationToken);
    }

    private static OrcamentoDTO ParaOrcamentoDTO(OrcamentoOutput orcamento) => new()
    {
        Servicos = [.. orcamento.Servicos.Select(ParaOrcamentoItemDTO)],
        Insumos = [.. orcamento.Insumos.Select(ParaOrcamentoItemDTO)]
    };

    private static OrcamentoItemDTO ParaOrcamentoItemDTO(OrcamentoItemOutput item) => new()
    {
        Nome = item.Nome,
        Quantidade = item.Quantidade,
        ValorUnitario = item.ValorUnitario,
        ValorTotal = item.ValorTotal
    };
}
