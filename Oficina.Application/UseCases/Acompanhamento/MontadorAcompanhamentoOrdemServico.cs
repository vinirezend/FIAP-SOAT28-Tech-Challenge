using Oficina.Application.UseCases.Acompanhamento.Dtos;
using Oficina.Application.UseCases.Acompanhamento.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Acompanhamento;

/// <summary>
/// Reúne a OS, o veículo, o cliente e o histórico de status. A regra das etapas fica na entidade
/// <see cref="Domain.Entities.OrdemServico"/>; aqui só se busca os dados e se monta a saída.
/// </summary>
public sealed class MontadorAcompanhamentoOrdemServico(
    IOrdemServicoRepository ordemServicoRepository,
    IVeiculoRepository veiculoRepository,
    IClienteRepository clienteRepository) : IMontadorAcompanhamentoOrdemServico
{
    public async Task<AcompanhamentoOrdemServicoOutput?> MontarAsync(int idOs, CancellationToken cancellationToken = default)
    {
        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return null;

        var veiculo = await veiculoRepository.ObterPorIdAsync(ordemServico.IdVeiculo, cancellationToken)
            ?? throw new InvalidOperationException("Veículo da OS não encontrado.");
        var cliente = await clienteRepository.ObterPorIdAsync(veiculo.IdCliente, cancellationToken)
            ?? throw new InvalidOperationException("Cliente do veículo não encontrado.");

        var historico = await ordemServicoRepository.ObterHistoricoStatusAsync(ordemServico.IdOs, cancellationToken);

        return new AcompanhamentoOrdemServicoOutput
        {
            IdOs = ordemServico.IdOs,
            Status = ordemServico.Status,
            OrcamentoRecusado = ordemServico.OrcamentoFoiRecusado(historico),
            ClienteNome = cliente.Nome,
            ClienteEmail = cliente.Email.Endereco,
            Placa = veiculo.Placa.Numero,
            Marca = veiculo.Marca,
            Modelo = veiculo.Modelo,
            Ano = veiculo.Ano,
            DataInicio = ordemServico.DataInicio,
            DataFim = ordemServico.DataFim,
            ValorTotal = ordemServico.Valor,
            Etapas = [.. ordemServico.ObterEtapas(historico).Select(etapa => new AcompanhamentoOrdemServicoEtapaOutput
            {
                Status = etapa.Status,
                Situacao = etapa.Situacao,
                Data = etapa.Data
            })]
        };
    }
}
