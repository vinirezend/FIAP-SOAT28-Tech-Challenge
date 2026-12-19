using Oficina.Application.UseCases.Orcamentos.Dtos;

namespace Oficina.Application.UseCases.Orcamentos.Interfaces;

/// <summary>
/// Monta o orçamento da OS a partir da OS, do veículo, do cliente e dos itens (serviços e insumos).
/// Não é um caso de uso (nenhum ator o aciona): é o código compartilhado pelos casos de uso
/// de consultar e de enviar o orçamento, para que um não precise chamar o outro.
/// </summary>
public interface IMontadorOrcamento
{
    /// <returns>O orçamento da OS, ou <c>null</c> se a OS não existir.</returns>
    /// <exception cref="InvalidOperationException">O veículo da OS ou o cliente do veículo não foi encontrado.</exception>
    Task<OrcamentoOutput?> MontarAsync(int idOs, CancellationToken cancellationToken = default);
}
