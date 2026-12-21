using Oficina.Domain.Entities;
using Oficina.Domain.Enum;

namespace Oficina.Application.UseCases.OrdensServico.Dtos;

/// <summary>
/// Dados de saída dos casos de uso de ordem de serviço. Não expõe a entidade pra fora da Application.
/// </summary>
public sealed record OrdemServicoOutput(
    int IdOs,
    int IdVeiculo,
    DateTime? DataInicio,
    DateTime? DataFim,
    decimal Valor,
    StatusOs? Status)
{
    public static OrdemServicoOutput De(OrdemServico ordemServico) => new(
        ordemServico.IdOs,
        ordemServico.IdVeiculo,
        ordemServico.DataInicio,
        ordemServico.DataFim,
        ordemServico.Valor,
        ordemServico.Status);
}
