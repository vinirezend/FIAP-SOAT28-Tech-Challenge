using Microsoft.Extensions.Logging;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class AlterarStatusOrdemServicoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    IServicoRepository servicoRepository,
    IInsumoRepository insumoRepository,
    ICurrentUser currentUser,
    TimeProvider timeProvider,
    IMontadorOrcamento montadorOrcamento,
    INotificadorCliente notificadorCliente,
    ILogger<AlterarStatusOrdemServicoUseCase> logger) : IAlterarStatusOrdemServicoUseCase
{
    public async Task<OrdemServicoOutput?> ExecutarAsync(int idOs, int idStatus, CancellationToken cancellationToken = default)
    {
        var idColaborador = currentUser.IdColaborador
            ?? throw new InvalidOperationException("O usuário autenticado não está vinculado a um colaborador.");

        var ordemServico = await ordemServicoRepository.ObterPorIdAsync(idOs, cancellationToken);
        if (ordemServico is null)
            return null;

        if ((StatusOs)idStatus == StatusOs.AguardandoAprovacao)
        {
            var valorFinal = await DefinirValorFinalAsync(idOs, cancellationToken);
            ordemServico.AtualizarValor(valorFinal);
        }

        var dataAlteracao = Agora();
        ordemServico.AlterarStatus((StatusOs)idStatus, dataAlteracao);

        await ordemServicoRepository.AlterarStatusAsync(ordemServico, idColaborador, dataAlteracao, cancellationToken);

        if (ordemServico.Status == StatusOs.AguardandoAprovacao)
            await EnviarOrcamentoAsync(idOs);

        return OrdemServicoOutput.De(ordemServico);
    }

    /// <summary>
    /// O status já foi gravado: uma falha ao montar/enviar o orçamento não desfaz a transição.
    /// O envio pode ser refeito pelo endpoint de reenvio do orçamento.
    /// </summary>
    private async Task EnviarOrcamentoAsync(int idOs)
    {
        try
        {
            var orcamento = await montadorOrcamento.MontarAsync(idOs, CancellationToken.None);
            if (orcamento is null)
                return;

            if (string.IsNullOrWhiteSpace(orcamento.ClienteEmail))
                throw new InvalidOperationException("Cliente não possui e-mail cadastrado.");

            await notificadorCliente.EnviarOrcamentoAsync(orcamento, null, CancellationToken.None);
        }
        catch (Exception ex)
        {
            // Ex.: veículo/cliente não encontrado, ou sem e-mail cadastrado. Mantém a OS em Aguardando aprovação.
            logger.LogError(ex, "Falha ao enviar o orçamento da OS {IdOs}. Use o reenvio do orçamento.", idOs);
        }
    }

    //VALIDAR SE PRECISA SER OTIMIZADO NO MVP
    // Atualiza item por item (uma transação cada) por simplicidade; se o número de itens por OS crescer,
    // dá pra otimizar fazendo todos os updates numa única transação e recalculando os.valor só uma vez no final.
    private async Task<decimal> DefinirValorFinalAsync(int idOs, CancellationToken cancellationToken)
    {
        var servicos = await ordemServicoRepository.ObterServicosAsync(idOs, cancellationToken);
        foreach (var item in servicos)
        {
            var servico = await servicoRepository.ObterPorIdAsync(item.IdServico, cancellationToken);
            if (servico is null || !servico.Ativo)
                throw new InvalidOperationException("Serviço não encontrado ou inativo.");

            item.AtualizarValorCobrado(servico.ValorEstipulado);
            await ordemServicoRepository.AtualizarQuantidadeServicoAsync(item, cancellationToken);
        }

        var insumos = await ordemServicoRepository.ObterInsumosAsync(idOs, cancellationToken);
        foreach (var item in insumos)
        {
            var insumo = await insumoRepository.ObterPorIdAsync(item.IdInsumo, cancellationToken);
            if (insumo is null || !insumo.Ativo)
                throw new InvalidOperationException("Insumo não encontrado ou inativo.");

            item.AtualizarValorCobrado(insumo.ValorUnitario);
            await ordemServicoRepository.AtualizarQuantidadeInsumoAsync(item, cancellationToken);
        }

        return servicos.Sum(s => s.ValorTotal) + insumos.Sum(i => i.ValorTotal);
    }

    // Colunas "timestamp without time zone": grava o horário UTC sem Kind.
    private DateTime Agora() => timeProvider.GetUtcNow().DateTime;
}
