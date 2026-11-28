using Moq;
using Oficina.Application.DTOs;
using Oficina.Application.Interfaces.Services;
using Oficina.Application.Templates;
using Oficina.Application.UseCases.Acompanhamento.Dtos;
using Oficina.Domain.Enum;
using Oficina.Infrastructure.Resources;

namespace Oficina.Tests.Infraestructure.Resources;

public class NotificadorClienteTests
{
    private readonly Mock<IEnvioLinkAssinadoService> _envioLinkAssinadoServiceMock = new();
    private readonly NotificadorCliente _sut;
    private EnvioLinkAssinadoDTO? _envio;

    public NotificadorClienteTests()
    {
        _envioLinkAssinadoServiceMock
            .Setup(s => s.EnviarAsync(It.IsAny<EnvioLinkAssinadoDTO>(), It.IsAny<CancellationToken>()))
            .Callback<EnvioLinkAssinadoDTO, CancellationToken>((envio, _) => _envio = envio)
            .ReturnsAsync(new LinkAssinadoDTO { Url = "https://api.oficina.test/api/acompanhamento-ordem-servico/1/cliente?expira=1&assinatura=abc" });

        _sut = new NotificadorCliente(_envioLinkAssinadoServiceMock.Object);
    }

    private static AcompanhamentoOrdemServicoOutput Acompanhamento(StatusOs? status = StatusOs.EmDiagnostico) => new()
    {
        IdOs = 1,
        Status = status,
        ClienteNome = "Lucas Ferreira",
        ClienteEmail = "lucas@example.com",
        Placa = "FFF2026",
        Marca = "Volkswagen",
        Modelo = "Gol"
    };

    [Fact]
    public async Task EnviarAcompanhamentoAsync_DeveEnviarEmailComLinkAssinadoDaPaginaDoCliente()
    {
        var resultado = await _sut.EnviarAcompanhamentoAsync(Acompanhamento(), 120);

        Assert.NotNull(resultado);
        Assert.NotNull(_envio);
        Assert.Equal("/api/acompanhamento-ordem-servico/1/cliente", _envio.Caminho);
        Assert.Equal("lucas@example.com", _envio.EmailDestinatario);
        Assert.Equal(TemplatesEmail.AcompanhamentoOrdemServicoAssunto, _envio.Assunto);
        Assert.Equal(NomesTemplate.AcompanhamentoOrdemServico.Email, _envio.Template);
        Assert.Equal(120, _envio.MinutosValidade);
        Assert.Equal("Lucas Ferreira", _envio.Parametros["nome"]);
        Assert.Equal("1", _envio.Parametros["idOs"]);
        Assert.Equal("Volkswagen Gol (FFF2026)", _envio.Parametros["veiculo"]);
        Assert.Equal("Em diagnóstico", _envio.Parametros["status"]);
    }

    [Fact]
    public async Task EnviarAcompanhamentoAsync_OsSemStatus_DeveUsarTextoPadrao()
    {
        await _sut.EnviarAcompanhamentoAsync(Acompanhamento(status: null), null);

        Assert.NotNull(_envio);
        Assert.Equal("Sem status", _envio.Parametros["status"]);
        Assert.Null(_envio.MinutosValidade);
    }
}
