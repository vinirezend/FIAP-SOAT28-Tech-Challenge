using Oficina.Application.Interfaces.Resources;
using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.OrdensServico;

public sealed class CadastrarOrdemServicoUseCase(
    IOrdemServicoRepository ordemServicoRepository,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : ICadastrarOrdemServicoUseCase
{
    public async Task<OrdemServicoOutput> ExecutarAsync(int idVeiculo, CancellationToken cancellationToken = default)
    {
        var idColaborador = currentUser.IdColaborador
            ?? throw new InvalidOperationException("O usuário autenticado não está vinculado a um colaborador.");

        var ordemServico = OrdemServico.Criar(idVeiculo);
        ordemServico = await ordemServicoRepository.AdicionarAsync(ordemServico, idColaborador, Agora(), cancellationToken);

        return OrdemServicoOutput.De(ordemServico);
    }

    // Colunas "timestamp without time zone": grava o horário UTC sem Kind.
    private DateTime Agora() => timeProvider.GetUtcNow().DateTime;
}
