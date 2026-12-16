using Oficina.Application.UseCases.Servicos.Dtos;
using Oficina.Application.UseCases.Servicos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Servicos;

/// <summary>
/// Obtém um serviço pelo seu ID. Retorna null se o serviço não for encontrado.
/// </summary>
public sealed class ObterServicoPorIdUseCase(IServicoRepository servicoRepository) : IObterServicoPorIdUseCase
{
    public async Task<ServicoOutput?> ExecutarAsync(int idServico, CancellationToken cancellationToken = default)
    {
        var servico = await servicoRepository.ObterPorIdAsync(idServico, cancellationToken);
        if (servico is null)
            return null;

        return ServicoOutput.De(servico);
    }
}
