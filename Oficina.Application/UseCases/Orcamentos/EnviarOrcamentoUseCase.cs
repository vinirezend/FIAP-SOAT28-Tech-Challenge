using Oficina.Application.DTOs;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Domain.Enum;

namespace Oficina.Application.UseCases.Orcamentos;

public sealed class EnviarOrcamentoUseCase(IMontadorOrcamento montador, INotificadorCliente notificadorCliente) : IEnviarOrcamentoUseCase
{
    public async Task<LinkAssinadoOutput?> ExecutarAsync(int idOs, int? minutosValidade, CancellationToken cancellationToken = default)
    {
        var orcamento = await montador.MontarAsync(idOs, cancellationToken);
        if (orcamento is null)
            return null;

        if (orcamento.Status != StatusOs.AguardandoAprovacao)
            throw new InvalidOperationException("O orçamento só pode ser enviado com a OS em Aguardando aprovação.");

        if (string.IsNullOrWhiteSpace(orcamento.ClienteEmail))
            throw new InvalidOperationException("Cliente não possui e-mail cadastrado.");

        return await notificadorCliente.EnviarOrcamentoAsync(orcamento, minutosValidade, cancellationToken);
    }
}
