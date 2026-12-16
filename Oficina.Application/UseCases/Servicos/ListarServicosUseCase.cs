using Oficina.Application.UseCases.Servicos.Dtos;
using Oficina.Application.UseCases.Servicos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Servicos;

/// <summary>
/// Lista todos os serviços cadastrados.
/// </summary>
public sealed class ListarServicosUseCase(IServicoRepository servicoRepository) : IListarServicosUseCase
{
    public async Task<IReadOnlyList<ServicoOutput>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var servicos = await servicoRepository.ObterTodosAsync(cancellationToken);
        return servicos.Select(ServicoOutput.De).ToList();
    }
}
