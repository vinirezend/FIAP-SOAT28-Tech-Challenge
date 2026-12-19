using Moq;
using Oficina.Application.DTOs;
using Oficina.Application.Interfaces.Services;
using Oficina.Application.Templates;
using Oficina.Application.UseCases.Orcamentos;
using Oficina.Application.UseCases.Orcamentos.Dtos;
using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Domain.Enum;

namespace Oficina.Tests.Application.UseCases.Orcamentos;

/// <summary>
/// Casos de uso de consultar e enviar o orçamento. O montador é simulado: a montagem
/// em si é coberta por <see cref="MontadorOrcamentoTests"/>.
/// </summary>
public class OrcamentoUseCasesTests
{
    private readonly Mock<IMontadorOrcamento> _montadorMock = new();
    private readonly Mock<IEnvioLinkAssinadoService> _envioLinkAssinadoServiceMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    private EnvioLinkAssinadoDTO? _envio;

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

    private EnviarOrcamentoUseCase CriarEnviar()
    {
        _envioLinkAssinadoServiceMock
            .Setup(s => s.EnviarAsync(It.IsAny<EnvioLinkAssinadoDTO>(), It.IsAny<CancellationToken>()))
            .Callback<EnvioLinkAssinadoDTO, CancellationToken>((envio, _) => _envio = envio)
            .ReturnsAsync(new LinkAssinadoDTO { ExpiraEm = DateTimeOffset.UtcNow });
        return new EnviarOrcamentoUseCase(_montadorMock.Object, _envioLinkAssinadoServiceMock.Object);
    }

    [Fact]
    public async Task Enviar_AguardandoAprovacao_DeveEnviarEmailComTabelaEBotoesAssinados()
    {
        _montadorMock.Setup(m => m.MontarAsync(1, _ct)).ReturnsAsync(CriarOrcamento());

        var resultado = await CriarEnviar().ExecutarAsync(1, 60, _ct);

        Assert.NotNull(resultado);
        Assert.NotNull(_envio);
        Assert.Equal("lucas@example.com", _envio.EmailDestinatario);
        Assert.Equal(TemplatesEmail.OrcamentoAssunto, _envio.Assunto);
        Assert.Equal(NomesTemplate.Orcamento.Email, _envio.Template);
        Assert.Equal(60, _envio.MinutosValidade);
        Assert.Equal("/api/orcamento/1/aprovar", _envio.LinksAssinados["aprovar"]);
        Assert.Equal("/api/orcamento/1/recusar", _envio.LinksAssinados["recusar"]);
        Assert.Equal("Lucas Ferreira", _envio.Parametros["nome"]);
        Assert.Equal("Volkswagen Gol (FFF2026)", _envio.Parametros["veiculo"]);
        Assert.Equal(TemplatesOrcamento.FormatarMoeda(331.6m), _envio.Parametros["valorTotal"]);

        var itens = _envio.ParametrosHtml["itens"];
        Assert.Contains("Troca de óleo", itens);
        Assert.Contains("Óleo 5W30", itens);
    }

    [Theory]
    [InlineData(StatusOs.Recebida)]
    [InlineData(StatusOs.EmDiagnostico)]
    [InlineData(StatusOs.EmExecucao)]
    public async Task Enviar_ForaDeAguardandoAprovacao_DeveLancarExcecaoSemEnviar(StatusOs status)
    {
        _montadorMock.Setup(m => m.MontarAsync(1, _ct)).ReturnsAsync(CriarOrcamento(status));

        await Assert.ThrowsAsync<InvalidOperationException>(() => CriarEnviar().ExecutarAsync(1, null, _ct));
        _envioLinkAssinadoServiceMock.Verify(s => s.EnviarAsync(It.IsAny<EnvioLinkAssinadoDTO>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Enviar_ClienteSemEmail_DeveLancarExcecaoSemEnviar(string email)
    {
        _montadorMock.Setup(m => m.MontarAsync(1, _ct)).ReturnsAsync(CriarOrcamento(email: email));

        await Assert.ThrowsAsync<InvalidOperationException>(() => CriarEnviar().ExecutarAsync(1, null, _ct));
        _envioLinkAssinadoServiceMock.Verify(s => s.EnviarAsync(It.IsAny<EnvioLinkAssinadoDTO>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Enviar_OsInexistente_DeveRetornarNullSemEnviar()
    {
        _montadorMock.Setup(m => m.MontarAsync(99, _ct)).ReturnsAsync((OrcamentoOutput?)null);

        Assert.Null(await CriarEnviar().ExecutarAsync(99, null, _ct));
        _envioLinkAssinadoServiceMock.Verify(s => s.EnviarAsync(It.IsAny<EnvioLinkAssinadoDTO>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion
}
