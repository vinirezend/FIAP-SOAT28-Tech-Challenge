using Oficina.Application.UseCases.Servicos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Servicos;

/// <summary>
/// Remove um serviço. A verificação de existência fica aqui, e não mais no controller.
/// </summary>
public sealed class RemoverServicoUseCase(IServicoRepository servicoRepository) : IRemoverServicoUseCase
{
    public async Task<bool> ExecutarAsync(int idServico, CancellationToken cancellationToken = default)
    {
        if (await servicoRepository.ObterPorIdAsync(idServico, cancellationToken) is null)
            return false;

        await servicoRepository.RemoverAsync(idServico, cancellationToken);
        return true;
    }
}
