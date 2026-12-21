using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface ICadastrarOrdemServicoUseCase
{
    /// <summary>Abre uma OS com status Recebida, registrada em nome do colaborador autenticado.</summary>
    Task<OrdemServicoOutput> ExecutarAsync(int idVeiculo, CancellationToken cancellationToken = default);
}
