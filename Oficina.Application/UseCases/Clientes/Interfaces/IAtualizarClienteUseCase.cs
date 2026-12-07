using Oficina.Application.UseCases.Clientes.Dtos;

namespace Oficina.Application.UseCases.Clientes.Interfaces;

public interface IAtualizarClienteUseCase
{
    /// <returns>O cliente atualizado, ou <c>null</c> se ele não existir.</returns>
    Task<ClienteOutput?> ExecutarAsync(AtualizarClienteInput input, CancellationToken cancellationToken = default);
}
