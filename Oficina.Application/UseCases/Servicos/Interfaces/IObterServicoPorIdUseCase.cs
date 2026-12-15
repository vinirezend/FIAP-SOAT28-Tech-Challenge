using Oficina.Application.UseCases.Servicos.Dtos;

namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface IObterServicoPorIdUseCase
{
    Task<ServicoOutput?> ExecutarAsync(int idServico, CancellationToken cancellationToken = default);
}
