namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface IRemoverServicoUseCase
{
    /// <returns><c>true</c> se o serviço foi removido; <c>false</c> se ele não existir.</returns>
    Task<bool> ExecutarAsync(int idServico, CancellationToken cancellationToken = default);
}
