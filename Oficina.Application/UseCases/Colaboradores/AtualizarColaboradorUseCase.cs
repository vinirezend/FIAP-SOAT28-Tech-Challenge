using Oficina.Application.UseCases.Colaboradores.Dtos;
using Oficina.Application.UseCases.Colaboradores.Interfaces;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.ValueObjects;

namespace Oficina.Application.UseCases.Colaboradores;

/// <summary>
/// Atualiza os dados de um colaborador. O CPF não pode ser alterado.
/// </summary>
public sealed class AtualizarColaboradorUseCase(IColaboradorRepository colaboradorRepository) : IAtualizarColaboradorUseCase
{
    public async Task<ColaboradorOutput?> ExecutarAsync(AtualizarColaboradorInput input, CancellationToken cancellationToken = default)
    {
        var colaborador = await colaboradorRepository.ObterPorIdAsync(input.IdColaborador, cancellationToken);
        if (colaborador is null)
            return null;

        colaborador.Atualizar(
            input.Nome,
            Email.Criar(input.Email),
            (Departamento)input.IdDepartamento,
            input.IdUsuario,
            input.Ativo);

        await colaboradorRepository.AtualizarAsync(colaborador, cancellationToken);
        return ColaboradorOutput.De(colaborador);
    }
}
