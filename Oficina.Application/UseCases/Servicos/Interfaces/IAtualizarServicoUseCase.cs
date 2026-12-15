
using Oficina.Application.UseCases.Servicos.Dtos;

namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface IAtualizarServicoUseCase
{
    Task<ServicoOutput?> ExecutarAsync(AtualizarServicoInput input, CancellationToken cancellationToken = default);
}