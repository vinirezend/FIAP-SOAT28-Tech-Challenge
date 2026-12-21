using Oficina.Domain.Entities;
using Oficina.Domain.Enum;

namespace Oficina.Application.UseCases.Orcamentos.Dtos;

/// <summary>
/// Estado da OS após o cliente responder ao orçamento (aprovar ou recusar).
/// </summary>
public sealed record OrcamentoRespostaOutput(
    int IdOs,
    int IdVeiculo,
    DateTime? DataInicio,
    DateTime? DataFim,
    decimal Valor,
    StatusOs? Status)
{
    public static OrcamentoRespostaOutput De(OrdemServico ordemServico) => new(
        ordemServico.IdOs,
        ordemServico.IdVeiculo,
        ordemServico.DataInicio,
        ordemServico.DataFim,
        ordemServico.Valor,
        ordemServico.Status);
}
