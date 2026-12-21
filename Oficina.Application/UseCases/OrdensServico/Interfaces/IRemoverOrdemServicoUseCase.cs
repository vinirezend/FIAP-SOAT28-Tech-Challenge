namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IRemoverOrdemServicoUseCase
{
    /// <returns><c>true</c> se a OS foi removida; <c>false</c> se ela não existir.</returns>
    /// <exception cref="InvalidOperationException">O status da OS não permite a remoção.</exception>
    Task<bool> ExecutarAsync(int idOs, CancellationToken cancellationToken = default);
}
