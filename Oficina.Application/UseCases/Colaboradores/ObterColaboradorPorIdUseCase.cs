using Oficina.Application.UseCases.Colaboradores.Dtos;
using Oficina.Application.UseCases.Colaboradores.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Colaboradores;

public sealed class ObterColaboradorPorIdUseCase(IColaboradorRepository colaboradorRepository) : IObterColaboradorPorIdUseCase
{
    public async Task<ColaboradorOutput?> ExecutarAsync(int idColaborador, CancellationToken cancellationToken = default)
    {
        var colaborador = await colaboradorRepository.ObterPorIdAsync(idColaborador, cancellationToken);
        return colaborador is null ? null : ColaboradorOutput.De(colaborador);
    }
}
