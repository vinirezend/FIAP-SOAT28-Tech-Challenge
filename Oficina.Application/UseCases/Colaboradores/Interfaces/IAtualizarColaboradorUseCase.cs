using Oficina.Application.UseCases.Colaboradores.Dtos;

namespace Oficina.Application.UseCases.Colaboradores.Interfaces;

public interface IAtualizarColaboradorUseCase
{
    Task<ColaboradorOutput?> ExecutarAsync(AtualizarColaboradorInput input, CancellationToken cancellationToken = default);
}
