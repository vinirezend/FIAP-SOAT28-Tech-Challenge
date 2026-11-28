using Moq;
using Oficina.Application.UseCases.Acompanhamento;
using Oficina.Application.UseCases.Acompanhamento.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.ValueObjects;

namespace Oficina.Tests.Application.UseCases.Acompanhamento;

/// <summary>
/// O montador busca os dados e monta a saída. A regra das etapas em si é coberta por
/// <see cref="Domain.Entities.OrdemServicoEtapasTests"/>.
/// </summary>
public class MontadorAcompanhamentoOrdemServicoTests
{
    private static readonly DateTime Recebida = new(2026, 10, 27, 12, 0, 0);
    private static readonly DateTime Aguardando = new(2026, 10, 29, 14, 0, 0);

    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly Mock<IVeiculoRepository> _veiculoRepositoryMock = new();
    private readonly Mock<IClienteRepository> _clienteRepositoryMock = new();
    private readonly MontadorAcompanhamentoOrdemServico _sut;

    public MontadorAcompanhamentoOrdemServicoTests()
    {
        _veiculoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Veiculo.Reconstituir(3, 9, Placa.Criar("FFF2026"), "Gol", "Volkswagen", 2019, TipoVeiculo.Carro));
        _clienteRepositoryMock
            .Setup(r => r.ObterPorIdAsync(9, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Cliente.Reconstituir(9, "Lucas Ferreira", Documento.Criar("32887790056"), Email.Criar("lucas@example.com"), Telefone.Criar("(19) 98888-8888")));

        _sut = new MontadorAcompanhamentoOrdemServico(
            _ordemServicoRepositoryMock.Object,
            _veiculoRepositoryMock.Object,
            _clienteRepositoryMock.Object);
    }

    private void ConfigurarOs(StatusOs? status, params OrdemServicoStatus[] historico)
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 331.6m, status));
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterHistoricoStatusAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(historico);
    }

    private static OrdemServicoStatus Historico(int id, StatusOs status, DateTime data) =>
        OrdemServicoStatus.Reconstituir(id, 1, status, 2, data);

    [Fact]
    public async Task MontarAsync_OsExistente_DeveReunirOsVeiculoClienteEEtapas()
    {
        ConfigurarOs(StatusOs.EmDiagnostico,
            Historico(1, StatusOs.Recebida, Recebida),
            Historico(2, StatusOs.EmDiagnostico, Aguardando));

        var acompanhamento = await _sut.MontarAsync(1);

        Assert.NotNull(acompanhamento);
        Assert.Equal(1, acompanhamento.IdOs);
        Assert.Equal(StatusOs.EmDiagnostico, acompanhamento.Status);
        Assert.False(acompanhamento.OrcamentoRecusado);
        Assert.Equal("Lucas Ferreira", acompanhamento.ClienteNome);
        Assert.Equal("lucas@example.com", acompanhamento.ClienteEmail);
        Assert.Equal("FFF2026", acompanhamento.Placa);
        Assert.Equal("Volkswagen", acompanhamento.Marca);
        Assert.Equal("Gol", acompanhamento.Modelo);
        Assert.Equal(2019, acompanhamento.Ano);
        Assert.Equal(331.6m, acompanhamento.ValorTotal);

        // As etapas vêm da entidade, apenas copiadas para a saída
        Assert.Equal(System.Enum.GetValues<StatusOs>(), acompanhamento.Etapas.Select(e => e.Status));
        Assert.Equal(
            new AcompanhamentoOrdemServicoEtapaOutput { Status = StatusOs.Recebida, Situacao = SituacaoEtapa.Concluida, Data = Recebida },
            acompanhamento.Etapas[0]);
        Assert.Equal(SituacaoEtapa.Atual, acompanhamento.Etapas[1].Situacao);
    }

    [Fact]
    public async Task MontarAsync_OrcamentoRecusado_DeveSinalizarNaSaida()
    {
        ConfigurarOs(StatusOs.Finalizada,
            Historico(1, StatusOs.Recebida, Recebida),
            Historico(2, StatusOs.AguardandoAprovacao, Aguardando),
            Historico(3, StatusOs.Finalizada, Aguardando.AddHours(1)));

        var acompanhamento = await _sut.MontarAsync(1);

        Assert.NotNull(acompanhamento);
        Assert.True(acompanhamento.OrcamentoRecusado);
    }

    [Fact]
    public async Task MontarAsync_OsInexistente_DeveRetornarNull()
    {
        Assert.Null(await _sut.MontarAsync(99));
    }

    [Fact]
    public async Task MontarAsync_VeiculoNaoEncontrado_DeveLancarInvalidOperationException()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 77, null, null, 0m, StatusOs.Recebida));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.MontarAsync(1));
    }

    [Fact]
    public async Task MontarAsync_ClienteNaoEncontrado_DeveLancarInvalidOperationException()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 0m, StatusOs.Recebida));
        _clienteRepositoryMock
            .Setup(r => r.ObterPorIdAsync(9, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.MontarAsync(1));
    }
}
