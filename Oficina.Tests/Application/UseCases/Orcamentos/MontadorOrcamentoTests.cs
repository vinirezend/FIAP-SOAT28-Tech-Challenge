using Moq;
using Oficina.Application.UseCases.Orcamentos;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.ValueObjects;

namespace Oficina.Tests.Application.UseCases.Orcamentos;

public class MontadorOrcamentoTests
{
    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly Mock<IVeiculoRepository> _veiculoRepositoryMock = new();
    private readonly Mock<IClienteRepository> _clienteRepositoryMock = new();
    private readonly Mock<IServicoRepository> _servicoRepositoryMock = new();
    private readonly Mock<IInsumoRepository> _insumoRepositoryMock = new();
    private readonly MontadorOrcamento _sut;

    public MontadorOrcamentoTests()
    {
        _veiculoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Veiculo.Reconstituir(3, 9, Placa.Criar("FFF2026"), "Gol", "Volkswagen", 2019, TipoVeiculo.Carro));
        _clienteRepositoryMock
            .Setup(r => r.ObterPorIdAsync(9, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Cliente.Reconstituir(9, "Lucas Ferreira", Documento.Criar("32887790056"), Email.Criar("lucas@example.com"), Telefone.Criar("(19) 98888-8888")));

        _ordemServicoRepositoryMock
            .Setup(r => r.ObterServicosAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoServico.Reconstituir(10, 1, 5, 2, 80m)]);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterInsumosAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoInsumo.Reconstituir(11, 1, 7, 4, 42.9m)]);
        _servicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Servico.Reconstituir(5, "Troca de óleo", "Descrição", 80m, true));
        _insumoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Insumo.Reconstituir(7, "Óleo 5W30", "Descrição", 42.9m, true, 40, 4));

        _sut = new MontadorOrcamento(
            _ordemServicoRepositoryMock.Object,
            _veiculoRepositoryMock.Object,
            _clienteRepositoryMock.Object,
            _servicoRepositoryMock.Object,
            _insumoRepositoryMock.Object);
    }

    private void ConfigurarOs(StatusOs? status) =>
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 331.6m, status));

    [Fact]
    public async Task MontarAsync_OsExistente_DeveReunirClienteVeiculoEItens()
    {
        ConfigurarOs(StatusOs.AguardandoAprovacao);

        var orcamento = await _sut.MontarAsync(1);

        Assert.NotNull(orcamento);
        Assert.Equal(1, orcamento.IdOs);
        Assert.Equal(StatusOs.AguardandoAprovacao, orcamento.Status);
        Assert.Equal("Lucas Ferreira", orcamento.ClienteNome);
        Assert.Equal("lucas@example.com", orcamento.ClienteEmail);
        Assert.Equal("FFF2026", orcamento.Placa);
        Assert.Equal("Volkswagen", orcamento.Marca);
        Assert.Equal("Gol", orcamento.Modelo);
        Assert.Equal(2019, orcamento.Ano);
        Assert.Equal(331.6m, orcamento.ValorTotal);

        var servico = Assert.Single(orcamento.Servicos);
        Assert.Equal("Troca de óleo", servico.Nome);
        Assert.Equal(2, servico.Quantidade);
        Assert.Equal(80m, servico.ValorUnitario);
        Assert.Equal(160m, servico.ValorTotal);

        var insumo = Assert.Single(orcamento.Insumos);
        Assert.Equal("Óleo 5W30", insumo.Nome);
        Assert.Equal(4, insumo.Quantidade);
        Assert.Equal(171.6m, insumo.ValorTotal);
    }

    [Fact]
    public async Task MontarAsync_ServicoNaoEncontrado_DeveUsarNomeDeItemNaoEncontrado()
    {
        ConfigurarOs(StatusOs.Recebida);
        _servicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Servico?)null);

        var orcamento = await _sut.MontarAsync(1);

        Assert.Equal("Item não encontrado", orcamento!.Servicos.Single().Nome);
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
