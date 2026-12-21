using Moq;
using Oficina.Application.DTOs;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.UseCases.Acompanhamento;
using Oficina.Application.UseCases.Acompanhamento.Dtos;
using Oficina.Application.UseCases.Acompanhamento.Interfaces;

namespace Oficina.Tests.Application.UseCases.Acompanhamento;

/// <summary>
/// Casos de uso de consultar e enviar o acompanhamento. O montador é simulado: a montagem
/// em si é coberta por <see cref="MontadorAcompanhamentoOrdemServicoTests"/>.
/// </summary>
public class AcompanhamentoOrdemServicoUseCasesTests
{
    private readonly Mock<IMontadorAcompanhamentoOrdemServico> _montadorMock = new();
    private readonly Mock<INotificadorCliente> _notificadorMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    private static AcompanhamentoOrdemServicoOutput Acompanhamento(string email = "lucas@example.com") => new()
    {
        IdOs = 1,
        ClienteNome = "Lucas Ferreira",
        ClienteEmail = email
    };

    #region ObterAcompanhamentoOrdemServicoUseCase

    [Fact]
    public async Task Obter_DeveRetornarOAndamentoMontado()
    {
        var acompanhamento = Acompanhamento();
        _montadorMock.Setup(m => m.MontarAsync(1, _ct)).ReturnsAsync(acompanhamento);

        var result = await new ObterAcompanhamentoOrdemServicoUseCase(_montadorMock.Object).ExecutarAsync(1, _ct);

        Assert.Same(acompanhamento, result);
    }

    [Fact]
    public async Task Obter_OsInexistente_DeveRetornarNull()
    {
        _montadorMock.Setup(m => m.MontarAsync(99, _ct)).ReturnsAsync((AcompanhamentoOrdemServicoOutput?)null);

        Assert.Null(await new ObterAcompanhamentoOrdemServicoUseCase(_montadorMock.Object).ExecutarAsync(99, _ct));
    }

    #endregion

    #region EnviarAcompanhamentoOrdemServicoUseCase

    private EnviarAcompanhamentoOrdemServicoUseCase CriarEnviar() => new(_montadorMock.Object, _notificadorMock.Object);

    [Fact]
    public async Task Enviar_OsExistente_DeveNotificarOClienteERetornarOLink()
    {
        var acompanhamento = Acompanhamento();
        var link = new LinkAssinadoOutput { Url = "https://api.oficina.test/link" };
        _montadorMock.Setup(m => m.MontarAsync(1, _ct)).ReturnsAsync(acompanhamento);
        _notificadorMock.Setup(n => n.EnviarAcompanhamentoAsync(acompanhamento, 120, _ct)).ReturnsAsync(link);

        var result = await CriarEnviar().ExecutarAsync(1, 120, _ct);

        Assert.Same(link, result);
        _notificadorMock.Verify(n => n.EnviarAcompanhamentoAsync(acompanhamento, 120, _ct), Times.Once);
    }

    [Fact]
    public async Task Enviar_OsInexistente_DeveRetornarNullSemNotificar()
    {
        _montadorMock.Setup(m => m.MontarAsync(99, _ct)).ReturnsAsync((AcompanhamentoOrdemServicoOutput?)null);

        Assert.Null(await CriarEnviar().ExecutarAsync(99, null, _ct));

        _notificadorMock.Verify(
            n => n.EnviarAcompanhamentoAsync(It.IsAny<AcompanhamentoOrdemServicoOutput>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Enviar_ClienteSemEmail_DeveLancarExcecaoSemNotificar(string email)
    {
        _montadorMock.Setup(m => m.MontarAsync(1, _ct)).ReturnsAsync(Acompanhamento(email));

        await Assert.ThrowsAsync<InvalidOperationException>(() => CriarEnviar().ExecutarAsync(1, null, _ct));

        _notificadorMock.Verify(
            n => n.EnviarAcompanhamentoAsync(It.IsAny<AcompanhamentoOrdemServicoOutput>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion
}
