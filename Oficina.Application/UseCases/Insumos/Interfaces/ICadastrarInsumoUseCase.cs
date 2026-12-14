using Oficina.Application.UseCases.Insumos.Dtos;

namespace Oficina.Application.UseCases.Insumos.Interfaces;

public interface ICadastrarInsumoUseCase
{
    Task<InsumoOutput> ExecutarAsync(CadastrarInsumoInput input, CancellationToken cancellationToken = default);
}
