using Oficina.Application.UseCases.Servicos.Dtos;

namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface IPesquisarServicoUseCase
{
    Task<IReadOnlyList<ServicoOutput>> ExecutarAsync(string termo, CancellationToken cancellationToken = default);
}
