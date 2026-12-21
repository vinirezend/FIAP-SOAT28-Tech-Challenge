using System.Globalization;
using Oficina.Application.DTOs;
using Oficina.Application.UseCases.Orcamentos.Dtos;

namespace Oficina.Application.Templates;

/// <summary>
/// Valores dos templates do orçamento: linhas da tabela do e-mail e as páginas
/// abertas pelo cliente ao clicar em Aprovar/Recusar.
/// </summary>
public static class TemplatesOrcamento
{
    private const string TituloPagina = "Oficina - Orçamento";
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    public static string FormatarMoeda(decimal valor) => valor.ToString("C", PtBr);

    /// <summary>
    /// Linhas &lt;tr&gt; da tabela de itens do orçamento, com os valores já codificados.
    /// </summary>
    // TODO: sobrecarga para o OrcamentoDTO antigo, usado só por OrcamentoService (Implementations/Services).
    // Remover quando esse service for desativado (depende da migração de OrdemServicoService).
    public static string GerarLinhasItens(OrcamentoDTO orcamento) => string.Concat(
        orcamento.Servicos.Select(item => GerarLinhaItem("Serviço", item.Nome, item.Quantidade, item.ValorUnitario, item.ValorTotal))
            .Concat(orcamento.Insumos.Select(item => GerarLinhaItem("Peça/Insumo", item.Nome, item.Quantidade, item.ValorUnitario, item.ValorTotal))));

    /// <summary>
    /// Mesmas linhas, a partir do Output do caso de uso de Orçamento. Usada pelo NotificadorCliente.
    /// </summary>
    public static string GerarLinhasItens(OrcamentoOutput orcamento) => string.Concat(
        orcamento.Servicos.Select(item => GerarLinhaItem("Serviço", item.Nome, item.Quantidade, item.ValorUnitario, item.ValorTotal))
            .Concat(orcamento.Insumos.Select(item => GerarLinhaItem("Peça/Insumo", item.Nome, item.Quantidade, item.ValorUnitario, item.ValorTotal))));

    private static string GerarLinhaItem(string tipo, string nome, int quantidade, decimal valorUnitario, decimal valorTotal) =>
        TemplateHtml.Renderizar(NomesTemplate.Orcamento.EmailItem, new Dictionary<string, string>
        {
            ["tipo"] = tipo,
            ["descricao"] = nome,
            ["quantidade"] = quantidade.ToString(PtBr),
            ["valorUnitario"] = FormatarMoeda(valorUnitario),
            ["valorTotal"] = FormatarMoeda(valorTotal)
        });

    /// <summary>
    /// Página aberta pelo botão do e-mail. A ação só acontece no POST do formulário, para que
    /// leitores de link de antivírus/e-mail (que fazem GET) não aprovem ou recusem sozinhos.
    /// </summary>
    public static string GerarPaginaConfirmacao(int idOs, bool aprovar, decimal valorTotal, string urlAcao) =>
        TemplateHtml.RenderizarPagina(TituloPagina,
            aprovar ? NomesTemplate.Orcamento.PaginaAprovar : NomesTemplate.Orcamento.PaginaRecusar,
            new Dictionary<string, string>
            {
                ["idOs"] = idOs.ToString(),
                ["valorTotal"] = FormatarMoeda(valorTotal),
                ["urlAcao"] = urlAcao
            });

    public static string GerarPaginaMensagem(string titulo, string mensagem) =>
        TemplateHtml.RenderizarPagina(TituloPagina, NomesTemplate.Comum.Mensagem,
            new Dictionary<string, string> { ["titulo"] = titulo, ["mensagem"] = mensagem });
}
