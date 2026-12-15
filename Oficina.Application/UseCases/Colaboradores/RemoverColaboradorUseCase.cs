using Oficina.Application.UseCases.Colaboradores.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Colaboradores;

/// <summary>
/// Remove um colaborador. A verificação de existência fica aqui, e não mais no controller.
/// </summary>
public sealed class RemoverColaboradorUseCase(IColaboradorRepository colaboradorRepository) : IRemoverColaboradorUseCase
{
    public async Task<bool> ExecutarAsync(int idColaborador, CancellationToken cancellationToken = default)
    {
        if (await colaboradorRepository.ObterPorIdAsync(idColaborador, cancellationToken) is null)
            return false;

        await colaboradorRepository.RemoverAsync(idColaborador, cancellationToken);
        return true;
    }
}
