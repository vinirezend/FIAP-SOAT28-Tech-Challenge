using Oficina.Application.UseCases.StatusOS.Dtos;

namespace Oficina.Application.UseCases.StatusOS.Interfaces;

public interface IObterStatusPorIdUseCase
{
    Task<StatusOutput?> ExecutarAsync(int idStatus, CancellationToken cancellationToken = default);
}
