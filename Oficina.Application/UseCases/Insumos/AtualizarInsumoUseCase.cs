using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Application.UseCases.Insumos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Insumos;

/// <summary>
/// Atualiza os dados de um insumo existente (nome, descrição, valor, situação e quantidades).
/// </summary>
public sealed class AtualizarInsumoUseCase(IInsumoRepository insumoRepository) : IAtualizarInsumoUseCase
{
    public async Task<InsumoOutput?> ExecutarAsync(AtualizarInsumoInput input, CancellationToken cancellationToken = default)
    {
        var insumo = await insumoRepository.ObterPorIdAsync(input.IdInsumo, cancellationToken);
        if (insumo == null)
            return null;

        insumo.Atualizar(
            input.Nome,
            input.Descricao,
            input.ValorUnitario,
            input.Ativo,
            input.QuantidadeEstoque,
            input.QuantidadeReservada);

        await insumoRepository.AtualizarAsync(insumo, cancellationToken);
        return InsumoOutput.De(insumo);
    }
}