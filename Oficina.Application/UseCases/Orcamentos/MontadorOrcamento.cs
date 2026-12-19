using Oficina.Application.UseCases.Orcamentos.Dtos;
using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Orcamentos;

public sealed class MontadorOrcamento(
    IOrdemServicoRepository ordemServicoRepository,
    IVeiculoRepository veiculoRepository,
    IClienteRepository clienteRepository,
    IServicoRepository servicoRepository,
    IInsumoRepository insumoRepository) : IMontadorOrcamento
{
    public async Task<OrcamentoOutput?> MontarAsync(int idOs, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return null;

        var veiculo = await veiculoRepository.ObterPorIdAsync(ordemServico.IdVeiculo, cancellationToken)
            ?? throw new InvalidOperationException("Veículo da OS não encontrado.");
        var cliente = await clienteRepository.ObterPorIdAsync(veiculo.IdCliente, cancellationToken)
            ?? throw new InvalidOperationException("Cliente do veículo não encontrado.");

        var servicos = new List<OrcamentoItemOutput>();
        foreach (var item in await ordemServicoRepository.ObterServicosAsync(ordemServico.IdOs, cancellationToken))
        {
            var servico = await servicoRepository.ObterPorIdAsync(item.IdServico, cancellationToken);
            servicos.Add(TransformaParaItem(servico?.Nome, item.Quantidade, item.ValorCobrado, item.ValorTotal));
        }

        var insumos = new List<OrcamentoItemOutput>();
        foreach (var item in await ordemServicoRepository.ObterInsumosAsync(ordemServico.IdOs, cancellationToken))
        {
            var insumo = await insumoRepository.ObterPorIdAsync(item.IdInsumo, cancellationToken);
            insumos.Add(TransformaParaItem(insumo?.Nome, item.Quantidade, item.ValorCobrado, item.ValorTotal));
        }

        return new OrcamentoOutput
        {
            IdOs = ordemServico.IdOs,
            Status = ordemServico.Status,
            ClienteNome = cliente.Nome,
            ClienteEmail = cliente.Email.Endereco,
            Placa = veiculo.Placa.Numero,
            Marca = veiculo.Marca,
            Modelo = veiculo.Modelo,
            Ano = veiculo.Ano,
            Servicos = servicos,
            Insumos = insumos,
            ValorTotal = ordemServico.Valor
        };
    }

    private static OrcamentoItemOutput TransformaParaItem(string? nome, int quantidade, decimal valorUnitario, decimal valorTotal) => new()
    {
        Nome = nome ?? "Item não encontrado",
        Quantidade = quantidade,
        ValorUnitario = valorUnitario,
        ValorTotal = valorTotal
    };
}
