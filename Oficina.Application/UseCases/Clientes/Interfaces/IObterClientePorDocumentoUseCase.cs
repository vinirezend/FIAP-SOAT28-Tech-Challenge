using Oficina.Application.UseCases.Clientes.Dtos;

namespace Oficina.Application.UseCases.Clientes.Interfaces;

public interface IObterClientePorDocumentoUseCase
{
    /// <returns>O cliente, ou <c>null</c> se nenhum cliente tiver o documento informado.</returns>
    Task<ClienteOutput?> ExecutarAsync(string documento, CancellationToken cancellationToken = default);
}
