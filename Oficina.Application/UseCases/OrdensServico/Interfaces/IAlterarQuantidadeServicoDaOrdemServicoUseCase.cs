using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IAlterarQuantidadeServicoDaOrdemServicoUseCase
{
    /// <returns>O item atualizado, ou <c>null</c> se a OS ou o item não existirem.</returns>
    Task<OrdemServicoServicoOutput?> ExecutarAsync(int idOs, int idOsServico, int quantidade, CancellationToken cancellationToken = default);
}
