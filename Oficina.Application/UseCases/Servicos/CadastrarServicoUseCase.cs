using Oficina.Application.UseCases.Servicos.Dtos;
using Oficina.Application.UseCases.Servicos.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Servicos;

/// <summary>
/// Cadastra um novo serviço. As validações de nome e valor estipulado ficam na entidade.
/// </summary>
public sealed class CadastrarServicoUseCase(IServicoRepository servicoRepository) : ICadastrarServicoUseCase
{
    public async Task<ServicoOutput> ExecutarAsync(CadastrarServicoInput input, CancellationToken cancellationToken = default)
    {
        var servico = Servico.Criar(
            input.Nome,
            input.Descricao,
            input.ValorEstipulado
        );

        var servicoCadastrado = await servicoRepository.AdicionarAsync(servico, cancellationToken);
        return ServicoOutput.De(servicoCadastrado);
    }
}
