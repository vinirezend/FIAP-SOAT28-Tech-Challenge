using Oficina.Application.Templates;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Acompanhamento;

/// <summary>
/// Monta o andamento da OS a partir da OS, do veículo, do cliente e do histórico de status.
/// Não é um caso de uso (nenhum ator o aciona): é o código compartilhado pelos casos de uso
/// de consultar e de enviar o acompanhamento, para que um não precise chamar o outro.
/// </summary>
public interface IMontadorAcompanhamentoOrdemServico
{
    /// <returns>O andamento da OS, ou <c>null</c> se a OS não existir.</returns>
    /// <exception cref="InvalidOperationException">O veículo da OS ou o cliente do veículo não foi encontrado.</exception>
    Task<AcompanhamentoOrdemServicoOutput?> MontarAsync(int idOs, CancellationToken cancellationToken = default);
}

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
        var etapas = MontarEtapas(ordemServico.Status, historico);

        return new AcompanhamentoOrdemServicoOutput
        {
            IdOs = ordemServico.IdOs,
            IdStatus = (int?)ordemServico.Status,
            Status = ordemServico.Status is { } status ? TemplatesAcompanhamentoOrdemServico.NomeStatus(status) : null,
            DescricaoStatus = DescreverStatus(ordemServico.Status, etapas),
            ClienteNome = cliente.Nome,
            ClienteEmail = cliente.Email.Endereco,
            Placa = veiculo.Placa.Numero,
            Marca = veiculo.Marca,
            Modelo = veiculo.Modelo,
            Ano = veiculo.Ano,
            DataInicio = ordemServico.DataInicio,
            DataFim = ordemServico.DataFim,
            ValorTotal = ordemServico.Valor,
            Etapas = etapas
        };
    }

    /// <summary>
    /// Uma etapa por status do fluxo. Etapa anterior ao status atual sem registro no
    /// histórico foi pulada (ex.: Em execução quando o orçamento é recusado).
    /// </summary>
    private static List<AcompanhamentoOrdemServicoEtapaOutput> MontarEtapas(StatusOs? statusAtual, IReadOnlyList<OrdemServicoStatus> historico) =>
        [.. Enum.GetValues<StatusOs>().Select(status =>
        {
            var data = historico.LastOrDefault(h => h.Status == status)?.DataInclusao;

            SituacaoEtapa situacao;
            if (status == statusAtual)
                situacao = SituacaoEtapa.Atual;
            else if (statusAtual is null || status > statusAtual)
                situacao = SituacaoEtapa.Pendente;
            else
                situacao = data is null ? SituacaoEtapa.NaoRealizada : SituacaoEtapa.Concluida;

            return new AcompanhamentoOrdemServicoEtapaOutput
            {
                IdStatus = (int)status,
                Nome = TemplatesAcompanhamentoOrdemServico.NomeStatus(status),
                Situacao = situacao,
                Data = data
            };
        })];

    private static string? DescreverStatus(StatusOs? statusAtual, List<AcompanhamentoOrdemServicoEtapaOutput> etapas)
    {
        if (statusAtual is null) return null;

        var orcamentoRecusado = statusAtual == StatusOs.Finalizada
            && etapas.Exists(e => e.IdStatus == (int)StatusOs.EmExecucao && e.Situacao == SituacaoEtapa.NaoRealizada);

        return orcamentoRecusado
            ? TemplatesAcompanhamentoOrdemServico.DescricaoOrcamentoRecusado
            : TemplatesAcompanhamentoOrdemServico.DescricaoStatus(statusAtual.Value);
    }
}
