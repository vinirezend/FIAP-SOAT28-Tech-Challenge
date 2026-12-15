using Oficina.Application.UseCases.Colaboradores.Dtos;

namespace Oficina.Application.UseCases.Colaboradores.Interfaces;

public interface ICadastrarColaboradorUseCase
{
    Task<ColaboradorOutput> ExecutarAsync(CadastrarColaboradorInput input, CancellationToken cancellationToken = default);
}
