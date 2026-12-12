using Oficina.Application.UseCases.Colaboradores.Dtos;
using Oficina.Application.UseCases.Colaboradores.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.ValueObjects;

namespace Oficina.Application.UseCases.Colaboradores;

public sealed class CadastrarColaboradorUseCase(IColaboradorRepository colaboradorRepository) : ICadastrarColaboradorUseCase
{
    public async Task<ColaboradorOutput> ExecutarAsync(CadastrarColaboradorInput input, CancellationToken cancellationToken = default)
    {
        var colaborador = Colaborador.Criar(
            input.Nome,
            Documento.Criar(input.Cpf),
            Email.Criar(input.Email),
            (Departamento)input.IdDepartamento,
            input.IdUsuario);

        colaborador = await colaboradorRepository.AdicionarAsync(colaborador, cancellationToken);
        return ColaboradorOutput.De(colaborador);
    }
}
