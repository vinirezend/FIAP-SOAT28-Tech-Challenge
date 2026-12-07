using Oficina.Application.UseCases.Clientes.Dtos;

namespace Oficina.Application.UseCases.Clientes.Interfaces;

public interface ICadastrarClienteUseCase
{
    Task<ClienteOutput> ExecutarAsync(CadastrarClienteInput input, CancellationToken cancellationToken = default);
}
