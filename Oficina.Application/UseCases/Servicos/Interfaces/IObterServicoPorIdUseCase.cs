using Oficina.Application.UseCases.Servicos.Dtos;

namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface IObterServicoPorIdUseCase
{
    /// <returns>O serviço correspondente ao ID, ou <c>null</c> se não encontrado.</returns>
    Task<ServicoOutput?> ExecutarAsync(int idServico, CancellationToken cancellationToken = default);
}
