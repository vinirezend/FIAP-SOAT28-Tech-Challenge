using Oficina.Application.UseCases.Clientes.Dtos;

namespace Oficina.Application.UseCases.Clientes.Interfaces;

public interface IListarClientesUseCase
{
    Task<IReadOnlyList<ClienteOutput>> ExecutarAsync(CancellationToken cancellationToken = default);
}
