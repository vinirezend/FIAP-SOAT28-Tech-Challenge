using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

// TODO: ObterTodosAsync só ordena por id_os DESC. O checklist da Fase 2 pede ordenar por status
// (Em Execução > Aguardando Aprovação > Diagnóstico > Recebida, mais antigas primeiro dentro do
// mesmo status) e excluir logicamente Finalizada/Entregue da listagem padrão. Ver Pendencias-Fase2.md.
public sealed class ListarOrdemServicoUseCase(IOrdemServicoRepository ordemServicoRepository) : IListarOrdemServicoUseCase
{
    public async Task<IReadOnlyList<OrdemServicoOutput>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var ordensServico = await ordemServicoRepository.ObterTodosAsync(cancellationToken);
        return [.. ordensServico.Select(OrdemServicoOutput.De)];
    }
}
