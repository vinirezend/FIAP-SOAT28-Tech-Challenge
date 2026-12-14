using Oficina.Application.UseCases.Insumos.Dtos;

namespace Oficina.Application.UseCases.Insumos.Interfaces;

public interface IPesquisarInsumosUseCase
{
    /// <returns>Os insumos cujo nome ou descrição contenham o termo informado.</returns>
    Task<IReadOnlyList<InsumoOutput>> ExecutarAsync(string termo, CancellationToken cancellationToken = default);
}
