using Oficina.Application.UseCases.Veiculos.Dtos;
using Oficina.Application.UseCases.Veiculos.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.ValueObjects;

namespace Oficina.Application.UseCases.Veiculos;

/// <summary>
/// Cadastra um novo veículo. As validações de placa, modelo, marca e ano ficam na entidade e nos value objects.
/// </summary>
public sealed class CadastrarVeiculoUseCase(IVeiculoRepository veiculoRepository) : ICadastrarVeiculoUseCase
{
    public async Task<VeiculoOutput> ExecutarAsync(CadastrarVeiculoInput input, CancellationToken cancellationToken = default)
    {
        var veiculo = Veiculo.Criar(
            input.IdCliente,
            Placa.Criar(input.Placa),
            input.Modelo,
            input.Marca,
            input.Ano,
            (TipoVeiculo)input.IdTipoVeiculo);

        veiculo = await veiculoRepository.AdicionarAsync(veiculo, cancellationToken);
        return VeiculoOutput.De(veiculo);
    }
}
