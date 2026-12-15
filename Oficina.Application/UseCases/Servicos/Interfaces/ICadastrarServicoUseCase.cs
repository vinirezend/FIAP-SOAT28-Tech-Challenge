using Oficina.Application.UseCases.Servicos.Dtos;

namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface ICadastrarServicoUseCase
{
    Task<ServicoOutput> ExecutarAsync(CadastrarServicoInput input, CancellationToken cancellationToken = default);
}