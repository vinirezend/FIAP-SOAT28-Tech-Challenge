using Oficina.Application.UseCases.Servicos.Dtos;

namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface IListarServicosUseCase
{
    /// <returns>Uma lista de todos os serviços.</returns>
    Task<IReadOnlyList<ServicoOutput>> ExecutarAsync(CancellationToken cancellationToken = default);
}
