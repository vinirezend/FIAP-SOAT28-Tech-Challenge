using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IObterTempoMedioExecucaoUseCase
{
    /// <summary>
    /// Tempo médio de execução (de Em Execução até Finalizada) das OS finalizadas, filtrando
    /// opcionalmente pelo período de finalização (datas inclusivas) e por um serviço incluído na OS.
    /// </summary>
    /// <returns>Nulo quando o serviço informado não existe.</returns>
    Task<TempoMedioExecucaoOutput?> ExecutarAsync(DateOnly? dataInicio, DateOnly? dataFim, int? idServico, CancellationToken cancellationToken = default);
}
