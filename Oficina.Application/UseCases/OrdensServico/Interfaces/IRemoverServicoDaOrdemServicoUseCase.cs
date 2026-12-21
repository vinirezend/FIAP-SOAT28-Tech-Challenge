namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IRemoverServicoDaOrdemServicoUseCase
{
    /// <returns><c>true</c> se o item foi removido; <c>false</c> se a OS ou o item não existirem.</returns>
    Task<bool> ExecutarAsync(int idOs, int idOsServico, CancellationToken cancellationToken = default);
}
