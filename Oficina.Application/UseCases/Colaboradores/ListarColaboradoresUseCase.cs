using Oficina.Application.UseCases.Colaboradores.Dtos;
using Oficina.Application.UseCases.Colaboradores.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Colaboradores;

public sealed class ListarColaboradoresUseCase(IColaboradorRepository colaboradorRepository) : IListarColaboradoresUseCase
{
    public async Task<IReadOnlyList<ColaboradorOutput>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var colaboradores = await colaboradorRepository.ObterTodosAsync(cancellationToken);
        return colaboradores.Select(ColaboradorOutput.De).ToList();
    }
}
