using Oficina.Application.Common;
using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class ObterTempoMedioExecucaoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    IServicoRepository servicoRepository) : IObterTempoMedioExecucaoUseCase
{
    public async Task<TempoMedioExecucaoOutput?> ExecutarAsync(DateOnly? dataInicio, DateOnly? dataFim, int? idServico, CancellationToken cancellationToken = default)
    {
        if (dataInicio > dataFim)
            throw new ArgumentException("A data inicial do período não pode ser maior que a data final.");

        if (idServico is not null && await servicoRepository.ObterPorIdAsync(idServico.Value, cancellationToken) is null)
            return null;

        // Os dias do período são no horário de Brasília; a data final é inclusiva (até o fim desse dia).
        DateTime? finalizadaAPartirDe = dataInicio is { } inicio ? HorarioBrasilia.InicioDoDiaEmUtc(inicio) : null;
        DateTime? finalizadaAntesDe = dataFim is { } fim ? HorarioBrasilia.InicioDoDiaEmUtc(fim.AddDays(1)) : null;

        var tempoMedio = await ordemServicoRepository.ObterTempoMedioExecucaoAsync(finalizadaAPartirDe, finalizadaAntesDe, idServico, cancellationToken);
        return TempoMedioExecucaoOutput.De(tempoMedio);
    }
}
