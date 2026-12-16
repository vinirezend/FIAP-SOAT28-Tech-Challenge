using Oficina.Application.UseCases.Servicos.Dtos;
using Oficina.Application.UseCases.Servicos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Servicos;

/// <summary>
/// Pesquisa serviços cujo nome ou descrição contenham o termo informado.
/// </summary>
public sealed class PesquisarServicoUseCase(IServicoRepository servicoRepository) : IPesquisarServicoUseCase
{
    public async Task<IReadOnlyList<ServicoOutput>> ExecutarAsync(string termo, CancellationToken cancellationToken = default)
    {
        var servicos = await servicoRepository.PesquisarAsync(termo, cancellationToken);
        if (servicos is null || !servicos.Any())
            return Array.Empty<ServicoOutput>();

        return servicos.Select(ServicoOutput.De).ToList();
    }
}
