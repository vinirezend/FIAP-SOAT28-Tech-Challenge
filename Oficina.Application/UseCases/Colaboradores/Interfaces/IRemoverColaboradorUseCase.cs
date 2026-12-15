namespace Oficina.Application.UseCases.Colaboradores.Interfaces;

public interface IRemoverColaboradorUseCase
{
    Task<bool> ExecutarAsync(int idColaborador, CancellationToken cancellationToken = default);
}
