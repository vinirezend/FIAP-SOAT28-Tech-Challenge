using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.Veiculo;
using Oficina.Application.UseCases.Veiculos.Dtos;
using Oficina.Application.UseCases.Veiculos.Interfaces;

namespace Oficina.Api.Tests.Controllers
{
    public class VeiculoControllerTests
    {
        private readonly Mock<ICadastrarVeiculoUseCase> _cadastrarMock = new();
        private readonly Mock<IAtualizarVeiculoUseCase> _atualizarMock = new();
        private readonly Mock<IObterVeiculoPorIdUseCase> _obterPorIdMock = new();
        private readonly Mock<IObterVeiculoPorPlacaUseCase> _obterPorPlacaMock = new();
        private readonly Mock<IListarVeiculosUseCase> _listarMock = new();
        private readonly Mock<IRemoverVeiculoUseCase> _removerMock = new();
        private readonly Mock<IUrlHelper> _urlMock = ControllerTestHelpers.CriarUrlHelperMock();
        private readonly VeiculoController _sut;
        private readonly CancellationToken _ct = new CancellationTokenSource().Token;

        public VeiculoControllerTests()
        {
            _sut = new VeiculoController { Url = _urlMock.Object };
        }

        #region Helpers

        private static VeiculoOutput CriarOutput(int id = 1, string modelo = "Gol") =>
            new(id, 5, "ABC1D23", modelo, "Volkswagen", 2020, 1);

        private static VeiculoRequest CriarRequest() => new()
        {
            Placa = "ABC1D23",
            Modelo = "Gol",
            Marca = "Volkswagen",
            Ano = 2020,
            IdCliente = 5,
            IdTipoVeiculo = 1
        };

        private static void AssertMapeado(VeiculoOutput output, VeiculoResponse response)
        {
            Assert.Equal(output.IdVeiculo, response.IdVeiculo);
            Assert.Equal(output.IdCliente, response.IdCliente);
            Assert.Equal(output.Placa, response.Placa);
            Assert.Equal(output.Modelo, response.Modelo);
            Assert.Equal(output.Marca, response.Marca);
            Assert.Equal(output.Ano, response.Ano);
            Assert.Equal(output.IdTipoVeiculo, response.IdTipoVeiculo);
        }

        #endregion

        #region ObterTodosAsync

        [Fact]
        public async Task ObterTodosAsync_ComVeiculos_DeveRetornarTodosMapeados()
        {
            var outputs = new List<VeiculoOutput> { CriarOutput(1, "Gol"), CriarOutput(2, "Uno") };
            _listarMock.Setup(u => u.ExecutarAsync(_ct)).ReturnsAsync(outputs);

            var result = await _sut.ObterTodosAsync(_listarMock.Object, _ct);

            var itens = result.Value!.ToList();
            Assert.Equal(2, itens.Count);
            AssertMapeado(outputs[0], itens[0]);
            AssertMapeado(outputs[1], itens[1]);
        }

        [Fact]
        public async Task ObterTodosAsync_SemVeiculos_DeveRetornarOkVazio()
        {
            _listarMock.Setup(u => u.ExecutarAsync(_ct)).ReturnsAsync(new List<VeiculoOutput>());

            var result = await _sut.ObterTodosAsync(_listarMock.Object, _ct);

            Assert.Empty(result.Value!);
        }

        #endregion

        #region ObterPorIdAsync

        [Fact]
        public async Task ObterPorIdAsync_Existente_DeveRetornarOk()
        {
            var output = CriarOutput();
            _obterPorIdMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(output);

            var result = await _sut.ObterPorIdAsync(1, _obterPorIdMock.Object, _ct);

            var ok = Assert.IsType<Ok<VeiculoResponse>>(result.Result);
            AssertMapeado(output, ok.Value!);
        }

        [Fact]
        public async Task ObterPorIdAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterPorIdMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync((VeiculoOutput?)null);

            var result = await _sut.ObterPorIdAsync(99, _obterPorIdMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region ObterPorPlacaAsync

        [Fact]
        public async Task ObterPorPlacaAsync_Existente_DeveRetornarOk()
        {
            var output = CriarOutput();
            _obterPorPlacaMock.Setup(u => u.ExecutarAsync("ABC1D23", _ct)).ReturnsAsync(output);

            var result = await _sut.ObterPorPlacaAsync("ABC1D23", _obterPorPlacaMock.Object, _ct);

            var ok = Assert.IsType<Ok<VeiculoResponse>>(result.Result);
            AssertMapeado(output, ok.Value!);
        }

        [Fact]
        public async Task ObterPorPlacaAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterPorPlacaMock.Setup(u => u.ExecutarAsync("ZZZ0Z00", _ct)).ReturnsAsync((VeiculoOutput?)null);

            var result = await _sut.ObterPorPlacaAsync("ZZZ0Z00", _obterPorPlacaMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region AdicionarAsync

        [Fact]
        public async Task AdicionarAsync_DeveEnviarInputAoUseCaseERetornarCreated()
        {
            var request = CriarRequest();
            var retorno = CriarOutput(7);
            _cadastrarMock.Setup(u => u.ExecutarAsync(It.IsAny<CadastrarVeiculoInput>(), _ct)).ReturnsAsync(retorno);

            var result = await _sut.AdicionarAsync(request, _cadastrarMock.Object, _ct);

            Assert.Equal(ControllerTestHelpers.LocationPadrao, result.Location);
            AssertMapeado(retorno, result.Value!);
            _cadastrarMock.Verify(u => u.ExecutarAsync(
                new CadastrarVeiculoInput(request.IdCliente, request.Placa, request.Modelo, request.Marca, request.Ano, request.IdTipoVeiculo),
                _ct), Times.Once);
            _urlMock.Verify(u => u.Action(It.Is<UrlActionContext>(c => c.Action == nameof(VeiculoController.ObterPorIdAsync))), Times.Once);
        }

        #endregion

        #region AtualizarAsync

        [Fact]
        public async Task AtualizarAsync_Existente_DeveEnviarInputComIdDaRotaERetornarOk()
        {
            var request = CriarRequest();
            var retorno = CriarOutput(3);
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarVeiculoInput>(), _ct)).ReturnsAsync(retorno);

            var result = await _sut.AtualizarAsync(3, request, _atualizarMock.Object, _ct);

            var ok = Assert.IsType<Ok<VeiculoResponse>>(result.Result);
            AssertMapeado(retorno, ok.Value!);
            _atualizarMock.Verify(u => u.ExecutarAsync(
                new AtualizarVeiculoInput(3, request.IdCliente, request.Placa, request.Modelo, request.Marca, request.Ano, request.IdTipoVeiculo),
                _ct), Times.Once);
        }

        [Fact]
        public async Task AtualizarAsync_Inexistente_DeveRetornarNotFound()
        {
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarVeiculoInput>(), _ct)).ReturnsAsync((VeiculoOutput?)null);

            var result = await _sut.AtualizarAsync(99, CriarRequest(), _atualizarMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region RemoverAsync

        [Fact]
        public async Task RemoverAsync_Existente_DeveRetornarNoContent()
        {
            _removerMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(true);

            var result = await _sut.RemoverAsync(1, _removerMock.Object, _ct);

            Assert.IsType<NoContent>(result.Result);
            _removerMock.Verify(u => u.ExecutarAsync(1, _ct), Times.Once);
        }

        [Fact]
        public async Task RemoverAsync_Inexistente_DeveRetornarNotFound()
        {
            _removerMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync(false);

            var result = await _sut.RemoverAsync(99, _removerMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion
    }
}
