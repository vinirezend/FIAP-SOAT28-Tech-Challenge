using Oficina.Application.DTOs;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.UseCases.Acompanhamento.Interfaces;

namespace Oficina.Application.UseCases.Acompanhamento;

/// <summary>
/// Envia ao cliente, por e-mail, um link assinado para acompanhar a OS sem login.
/// Só orquestra: monta o andamento, aplica a regra do e-mail e delega o envio à porta <see cref="INotificadorCliente"/>,
/// sem saber de template, HTML ou rota.
/// </summary>
public sealed class EnviarAcompanhamentoOrdemServicoUseCase(
    IMontadorAcompanhamentoOrdemServico montador,
    INotificadorCliente notificadorCliente) : IEnviarAcompanhamentoOrdemServicoUseCase
{
    public async Task<LinkAssinadoOutput?> ExecutarAsync(int idOs, int? minutosValidade, CancellationToken cancellationToken = default)
    {
        var acompanhamento = await montador.MontarAsync(idOs, cancellationToken);
        if (acompanhamento is null)
            return null;

        if (string.IsNullOrWhiteSpace(acompanhamento.ClienteEmail))
            throw new InvalidOperationException("Cliente não possui e-mail cadastrado.");

        return await notificadorCliente.EnviarAcompanhamentoAsync(acompanhamento, minutosValidade, cancellationToken);
    }
}
