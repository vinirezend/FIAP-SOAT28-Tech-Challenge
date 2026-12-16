using Oficina.Application.UseCases.Servicos.Dtos;

namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface IPesquisarServicoUseCase
{
    /// <returns>Os serviços cujo nome ou descrição contenham o termo informado.</returns>
    Task<IReadOnlyList<ServicoOutput>> ExecutarAsync(string termo, CancellationToken cancellationToken = default);
}
