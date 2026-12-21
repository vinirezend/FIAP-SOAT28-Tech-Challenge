using Moq;
using Oficina.Application.DTOs;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.UseCases.Orcamentos;
using Oficina.Application.UseCases.Orcamentos.Dtos;
using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Domain.Enum;

namespace Oficina.Tests.Application.UseCases.Orcamentos;

/// <summary>
/// Casos de uso de consultar e enviar o orçamento. O montador é simulado: a montagem
/// em si é coberta por <see cref="MontadorOrcamentoTests"/>. O envio em si (template, e-mail)
/// é coberto por <see cref="Infraestructure.Resources.NotificadorClienteTests"/>.
/// </summary>
public class OrcamentoUseCasesTests
{
    private readonly Mock<IMontadorOrcamento> _montadorMock = new();
    private readonly Mock<INotificadorCliente> _notificadorMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    private static OrcamentoOutput CriarOrcamento(StatusOs? status = StatusOs.AguardandoAprovacao, string email = "lucas@example.com") => new()
    {
        IdOs = 1,
        Status = status,
        ClienteNome = "Lucas Ferreira",
        ClienteEmail = email,
        Placa = "FFF2026",
        Marca = "Volkswagen",
        Modelo = "Gol",
        Ano = 2019,
        Servicos = [new() { Nome = "Troca de óleo", Quantidade = 2, ValorUnitario = 80m, ValorTotal = 160m }],
        Insumos = [new() { Nome = "Óleo 5W30", Quantidade = 4, ValorUnitario = 42.9m, ValorTotal = 171.6m }],
        ValorTotal = 331.6m
    };

    #region ObterOrcamentoUseCase

    [Fact]
    public async Task Obter_DeveRetornarOOrcamentoMontado()
    {
        var orcamento = CriarOrcamento();
        _montadorMock.Setup(m => m.MontarAsync(1, _ct)).ReturnsAsync(orcamento);

        var result = await new ObterOrcamentoUseCase(_montadorMock.Object).ExecutarAsync(1, _ct);

        Assert.Same(orcamento, result);
    }

    [Fact]
    public async Task Obter_OsInexistente_DeveRetornarNull()
    {
        _montadorMock.Setup(m => m.MontarAsync(99, _ct)).ReturnsAsync((OrcamentoOutput?)null);

        Assert.Null(await new ObterOrcamentoUseCase(_montadorMock.Object).ExecutarAsync(99, _ct));
    }

    #endregion

    #region EnviarOrcamentoUseCase

    private EnviarOrcamentoUseCase CriarEnviar() => new(_montadorMock.Object, _notificadorMock.Object);

    [Fact]
    public async Task Enviar_AguardandoAprovacao_DeveNotificarOClienteERetornarOLink()
    {
        var orcamento = CriarOrcamento();
        var link = new LinkAssinadoOutput { Url = "https://api.oficina.test/api/orcamento/1/aprovar" };
        _montadorMock.Setup(m => m.MontarAsync(1, _ct)).ReturnsAsync(orcamento);
        _notificadorMock.Setup(n => n.EnviarOrcamentoAsync(orcamento, 60, _ct)).ReturnsAsync(link);

        var resultado = await CriarEnviar().ExecutarAsync(1, 60, _ct);

        Assert.Same(link, resultado);
        _notificadorMock.Verify(n => n.EnviarOrcamentoAsync(orcamento, 60, _ct), Times.Once);
    }

    [Theory]
    [InlineData(StatusOs.Recebida)]
    [InlineData(StatusOs.EmDiagnostico)]
    [InlineData(StatusOs.EmExecucao)]
    public async Task Enviar_ForaDeAguardandoAprovacao_DeveLancarExcecaoSemNotificar(StatusOs status)
    {
        _montadorMock.Setup(m => m.MontarAsync(1, _ct)).ReturnsAsync(CriarOrcamento(status));

        await Assert.ThrowsAsync<InvalidOperationException>(() => CriarEnviar().ExecutarAsync(1, null, _ct));

        _notificadorMock.Verify(
            n => n.EnviarOrcamentoAsync(It.IsAny<OrcamentoOutput>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Enviar_ClienteSemEmail_DeveLancarExcecaoSemNotificar(string email)
    {
        _montadorMock.Setup(m => m.MontarAsync(1, _ct)).ReturnsAsync(CriarOrcamento(email: email));

        await Assert.ThrowsAsync<InvalidOperationException>(() => CriarEnviar().ExecutarAsync(1, null, _ct));

        _notificadorMock.Verify(
            n => n.EnviarOrcamentoAsync(It.IsAny<OrcamentoOutput>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Enviar_OsInexistente_DeveRetornarNullSemNotificar()
    {
        _montadorMock.Setup(m => m.MontarAsync(99, _ct)).ReturnsAsync((OrcamentoOutput?)null);

        Assert.Null(await CriarEnviar().ExecutarAsync(99, null, _ct));

        _notificadorMock.Verify(
            n => n.EnviarOrcamentoAsync(It.IsAny<OrcamentoOutput>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion
}
