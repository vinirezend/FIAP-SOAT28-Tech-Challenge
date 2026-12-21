using Oficina.Domain.Entities;
using Oficina.Domain.Enum;

namespace Oficina.Application.UseCases.OrdensServico.Dtos;

/// <summary>
/// Um registro do histórico de status da OS: quando mudou e quem registrou a mudança.
/// </summary>
public sealed record OrdemServicoStatusOutput(
    int IdOsStatus,
    int IdOs,
    StatusOs Status,
    int IdColaborador,
    DateTime DataInclusao)
{
    public static OrdemServicoStatusOutput De(OrdemServicoStatus status) => new(
        status.IdOsStatus,
        status.IdOs,
        status.Status,
        status.IdColaborador,
        status.DataInclusao);
}
