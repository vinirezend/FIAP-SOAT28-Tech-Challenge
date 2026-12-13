using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Application.UseCases.Insumos.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Insumos;

/// <summary>
/// Cadastra um novo insumo. As validações de nome, valor unitário e quantidade ficam na entidade.
/// </summary>
public sealed class CadastrarInsumoUseCase(IInsumoRepository insumoRepository) : ICadastrarInsumoUseCase
{
    public async Task<InsumoOutput> ExecutarAsync(CadastrarInsumoInput input, CancellationToken cancellationToken = default)
    {
        var insumo = Insumo.Criar(
            input.Nome,
            input.Descricao,
            input.ValorUnitario,
            input.QuantidadeEstoque
        );

        var insumoCadastrado = await insumoRepository.AdicionarAsync(insumo, cancellationToken);
        return InsumoOutput.De(insumoCadastrado);
    }
}
