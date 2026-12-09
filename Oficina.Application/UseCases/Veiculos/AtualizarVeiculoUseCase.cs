using Oficina.Application.UseCases.Veiculos.Dtos;
using Oficina.Application.UseCases.Veiculos.Interfaces;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.ValueObjects;

namespace Oficina.Application.UseCases.Veiculos;

/// <summary>
/// Atualiza os dados de um veículo existente (cliente, placa, modelo, marca, ano e tipo).
/// </summary>
public sealed class AtualizarVeiculoUseCase(IVeiculoRepository veiculoRepository) : IAtualizarVeiculoUseCase
{
    public async Task<VeiculoOutput?> ExecutarAsync(AtualizarVeiculoInput input, CancellationToken cancellationToken = default)
    {
        var veiculo = await veiculoRepository.ObterPorIdAsync(input.IdVeiculo, cancellationToken);
        if (veiculo is null)
            return null;

        veiculo.Atualizar(
            input.IdCliente,
            Placa.Criar(input.Placa),
            input.Modelo,
            input.Marca,
            input.Ano,
            (TipoVeiculo)input.IdTipoVeiculo);

        await veiculoRepository.AtualizarAsync(veiculo, cancellationToken);
        return VeiculoOutput.De(veiculo);
    }
}
