using Oficina.Application.UseCases.Acompanhamento.Dtos;

namespace Oficina.Application.UseCases.Acompanhamento.Interfaces;

/// <summary>
/// Monta o andamento da OS a partir da OS, do veículo, do cliente e do histórico de status.
/// Não é um caso de uso (nenhum ator o aciona): é o código compartilhado pelos casos de uso
/// de consultar e de enviar o acompanhamento, para que um não precise chamar o outro.
/// </summary>
public interface IMontadorAcompanhamentoOrdemServico
{
    /// <returns>O andamento da OS, ou <c>null</c> se a OS não existir.</returns>
    /// <exception cref="InvalidOperationException">O veículo da OS ou o cliente do veículo não foi encontrado.</exception>
    Task<AcompanhamentoOrdemServicoOutput?> MontarAsync(int idOs, CancellationToken cancellationToken = default);
}
