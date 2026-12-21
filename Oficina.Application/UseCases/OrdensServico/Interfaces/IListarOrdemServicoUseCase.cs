using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IListarOrdemServicoUseCase
{
    Task<IReadOnlyList<OrdemServicoOutput>> ExecutarAsync(CancellationToken cancellationToken = default);
}
