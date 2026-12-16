using Oficina.Application.UseCases.Servicos.Dtos;
using Oficina.Application.UseCases.Servicos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Servicos;

/// <summary>
/// Atualiza os dados de um serviço existente (nome, descrição, valor e situação).
/// </summary>
public sealed class AtualizarServicoUseCase(IServicoRepository servicoRepository) : IAtualizarServicoUseCase
{
    public async Task<ServicoOutput?> ExecutarAsync(AtualizarServicoInput input, CancellationToken cancellationToken = default)
    {
        var servico = await servicoRepository.ObterPorIdAsync(input.IdServico, cancellationToken);
        if (servico == null)
            return null;

        servico.Atualizar(
            input.Nome,
            input.Descricao,
            input.ValorEstipulado,
            input.Ativo);

        await servicoRepository.AtualizarAsync(servico, cancellationToken);
        return ServicoOutput.De(servico);
    }
}
