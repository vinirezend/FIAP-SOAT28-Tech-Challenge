using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IAlterarStatusOrdemServicoUseCase
{
    /// <summary>Avança a OS para o próximo status do fluxo, registrado em nome do colaborador autenticado.</summary>
    /// <returns>A OS atualizada, ou <c>null</c> se ela não existir.</returns>
    Task<OrdemServicoOutput?> ExecutarAsync(int idOs, int idStatus, CancellationToken cancellationToken = default);
}
