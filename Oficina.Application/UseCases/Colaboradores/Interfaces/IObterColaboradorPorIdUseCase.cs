using Oficina.Application.UseCases.Colaboradores.Dtos;

namespace Oficina.Application.UseCases.Colaboradores.Interfaces;

public interface IObterColaboradorPorIdUseCase
{
    Task<ColaboradorOutput?> ExecutarAsync(int idColaborador, CancellationToken cancellationToken = default);
}
