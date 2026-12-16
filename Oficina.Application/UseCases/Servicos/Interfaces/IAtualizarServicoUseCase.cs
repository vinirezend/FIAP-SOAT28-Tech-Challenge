using Oficina.Application.UseCases.Servicos.Dtos;

namespace Oficina.Application.UseCases.Servicos.Interfaces;

public interface IAtualizarServicoUseCase
{
    /// <returns>O serviço atualizado, ou <c>null</c> se ele não existir.</returns>
    Task<ServicoOutput?> ExecutarAsync(AtualizarServicoInput input, CancellationToken cancellationToken = default);
}