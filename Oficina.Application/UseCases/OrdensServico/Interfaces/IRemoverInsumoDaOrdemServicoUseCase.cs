namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IRemoverInsumoDaOrdemServicoUseCase
{
    /// <summary>Remove o insumo da OS e libera a reserva de estoque.</summary>
    /// <returns><c>true</c> se o item foi removido; <c>false</c> se a OS ou o item não existirem.</returns>
    Task<bool> ExecutarAsync(int idOs, int idOsInsumo, CancellationToken cancellationToken = default);
}
