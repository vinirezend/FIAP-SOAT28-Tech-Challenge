namespace Oficina.Application.UseCases.Orcamentos.Interfaces;

/// <summary>
/// Descobre quem deve assinar, no histórico de status, a resposta do cliente ao orçamento.
/// Não é um caso de uso (nenhum ator o aciona): é o código compartilhado pelos casos de uso
/// de aprovar e de recusar, para que um não precise chamar o outro.
/// </summary>
public interface IColaboradorResponsavelOrcamento
{
    /// <summary>
    /// O cliente responde sem login, mas o histórico exige colaborador:
    /// retorna quem colocou a OS em Aguardando aprovação.
    /// </summary>
    /// <exception cref="InvalidOperationException">O histórico da OS não possui registro de Aguardando aprovação.</exception>
    Task<int> ObterAsync(int idOs, CancellationToken cancellationToken = default);
}
