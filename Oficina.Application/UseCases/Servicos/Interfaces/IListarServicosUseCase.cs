using Oficina.Application.UseCases.Servicos.Dtos;

namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface IListarServicosUseCase
{
    Task<IReadOnlyList<ServicoOutput>> ExecutarAsync(CancellationToken cancellationToken = default);
}
