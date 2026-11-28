using Oficina.Application.DTOs;
using Oficina.Application.Interfaces.Resources;

namespace Oficina.Application.UseCases.Acompanhamento;

public interface IEnviarAcompanhamentoOrdemServicoUseCase
{
    /// <returns>O link enviado ao cliente, ou <c>null</c> se a OS não existir.</returns>
    Task<LinkAssinadoDTO?> ExecutarAsync(int idOs, int? minutosValidade, CancellationToken cancellationToken = default);
}

/// <summary>
/// Envia ao cliente, por e-mail, um link assinado para acompanhar a OS sem login.
/// Só orquestra: monta o andamento, aplica a regra do e-mail e delega o envio à porta <see cref="INotificadorCliente"/>,
/// sem saber de template, HTML ou rota.
/// </summary>
public sealed class EnviarAcompanhamentoOrdemServicoUseCase(
    IMontadorAcompanhamentoOrdemServico montador,
    INotificadorCliente notificadorCliente) : IEnviarAcompanhamentoOrdemServicoUseCase
{
    public async Task<LinkAssinadoDTO?> ExecutarAsync(int idOs, int? minutosValidade, CancellationToken cancellationToken = default)
    {
        var acompanhamento = await montador.MontarAsync(idOs, cancellationToken);
        if (acompanhamento is null)
            return null;

        if (string.IsNullOrWhiteSpace(acompanhamento.ClienteEmail))
            throw new InvalidOperationException("Cliente não possui e-mail cadastrado.");

        return await notificadorCliente.EnviarAcompanhamentoAsync(acompanhamento, minutosValidade, cancellationToken);
    }
}
