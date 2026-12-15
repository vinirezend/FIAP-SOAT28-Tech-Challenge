namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface IRemoverServicoUseCase
{
    Task ExecutarAsync(int idServico, CancellationToken cancellationToken = default);
}
