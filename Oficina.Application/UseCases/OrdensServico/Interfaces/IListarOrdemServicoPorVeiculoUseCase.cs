using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IListarOrdemServicoPorVeiculoUseCase
{
    Task<IReadOnlyList<OrdemServicoOutput>> ExecutarAsync(int idVeiculo, CancellationToken cancellationToken = default);
}
