using Oficina.Domain.Models;

namespace Oficina.Application.UseCases.OrdensServico.Dtos;

/// <summary>
/// Média do tempo de execução (início da execução até a finalização) das OS consideradas.
/// TempoMedio é nulo quando nenhuma OS atende aos filtros.
/// </summary>
public sealed record TempoMedioExecucaoOutput(int QuantidadeOrdens, TimeSpan? TempoMedio)
{
    public static TempoMedioExecucaoOutput De(TempoMedioExecucao tempoMedio) => new(
        tempoMedio.QuantidadeOrdens,
        tempoMedio.TempoMedio);
}
