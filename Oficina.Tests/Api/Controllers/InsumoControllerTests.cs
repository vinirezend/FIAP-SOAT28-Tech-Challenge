using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.Insumo;
using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Application.UseCases.Insumos.Interfaces;

namespace Oficina.Api.Tests.Controllers
{
    public class InsumoControllerTests
    {
        private readonly Mock<ICadastrarInsumoUseCase> _cadastrarMock = new();
        private readonly Mock<IAtualizarInsumoUseCase> _atualizarMock = new();
        private readonly Mock<IObterInsumoPorIdUseCase> _obterPorIdMock = new();
        private readonly Mock<IListarInsumosUseCase> _listarMock = new();
        private readonly Mock<IPesquisarInsumosUseCase> _pesquisarMock = new();
        private readonly Mock<IRemoverInsumoUseCase> _removerMock = new();
        private readonly Mock<IAdicionarEstoqueInsumoUseCase> _adicionarEstoqueMock = new();
        private readonly Mock<IRetirarEstoqueInsumoUseCase> _retirarEstoqueMock = new();
        private readonly Mock<IAdicionarReservaInsumoUseCase> _adicionarReservaMock = new();
        private readonly Mock<IRetirarReservaInsumoUseCase> _retirarReservaMock = new();
        private readonly Mock<IUrlHelper> _urlMock = ControllerTestHelpers.CriarUrlHelperMock();
        private readonly InsumoController _sut;
        private readonly CancellationToken _ct = new CancellationTokenSource().Token;

        public InsumoControllerTests()
        {
            _sut = new InsumoController { Url = _urlMock.Object };
        }

        #region Helpers

        private static InsumoOutput CriarOutput(int id = 1, string nome = "Óleo 5W30") =>
            new(id, nome, "Óleo sintético 1L", 45.90m, true, 10, 2);

        private static InsumoCreateRequest CriarCreateRequest() => new()
        {
            Nome = "Óleo 5W30",
            Descricao = "Óleo sintético 1L",
            ValorUnitario = 45.90m,
            QuantidadeEstoque = 10
        };

        private static InsumoUpdateRequest CriarUpdateRequest() => new()
        {
            Nome = "Novo",
            Descricao = "Nova desc",
            ValorUnitario = 60m,
            Ativo = false,
            QuantidadeEstoque = 20,
            QuantidadeReservada = 5
        };

        private static void AssertMapeado(InsumoOutput output, InsumoResponse response)
        {
            Assert.Equal(output.IdInsumo, response.IdInsumo);
            Assert.Equal(output.Nome, response.Nome);
            Assert.Equal(output.Descricao, response.Descricao);
            Assert.Equal(output.ValorUnitario, response.ValorUnitario);
            Assert.Equal(output.Ativo, response.Ativo);
            Assert.Equal(output.QuantidadeEstoque, response.QuantidadeEstoque);
            Assert.Equal(output.QuantidadeReservada, response.QuantidadeReservada);
        }

        private static void AssertQuantidade(InsumoOutput output, InsumoQuantidadeResponse response)
        {
            Assert.Equal(output.Nome, response.Nome);
            Assert.Equal(output.QuantidadeEstoque, response.QuantidadeEstoque);
            Assert.Equal(output.QuantidadeReservada, response.QuantidadeReservada);
        }

        #endregion

        #region ObterPorIdAsync

        [Fact]
        public async Task ObterPorIdAsync_Existente_DeveRetornarOk()
        {
            var output = CriarOutput();
            _obterPorIdMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(output);

            var result = await _sut.ObterPorIdAsync(1, _obterPorIdMock.Object, _ct);

            var ok = Assert.IsType<Ok<InsumoResponse>>(result.Result);
            AssertMapeado(output, ok.Value!);
        }

        [Fact]
        public async Task ObterPorIdAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterPorIdMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync((InsumoOutput?)null);

            var result = await _sut.ObterPorIdAsync(99, _obterPorIdMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region ObterTodosAsync

        [Fact]
        public async Task ObterTodosAsync_ComInsumos_DeveRetornarTodosMapeados()
        {
            var outputs = new List<InsumoOutput> { CriarOutput(1, "Insumo 1"), CriarOutput(2, "Insumo 2") };
            _listarMock.Setup(u => u.ExecutarAsync(_ct)).ReturnsAsync(outputs);

            var result = await _sut.ObterTodosAsync(_listarMock.Object, _ct);

            var itens = result.Value!.ToList();
            Assert.Equal(2, itens.Count);
            AssertMapeado(outputs[0], itens[0]);
            AssertMapeado(outputs[1], itens[1]);
        }

        #endregion

        #region PesquisarAsync

        [Fact]
        public async Task PesquisarAsync_DeveRepassarTermoERetornarMapeados()
        {
            var outputs = new List<InsumoOutput> { CriarOutput(1, "Óleo A") };
            _pesquisarMock.Setup(u => u.ExecutarAsync("óleo", _ct)).ReturnsAsync(outputs);

            var result = await _sut.PesquisarAsync("óleo", _pesquisarMock.Object, _ct);

            var itens = result.Value!.ToList();
            Assert.Single(itens);
            AssertMapeado(outputs[0], itens[0]);
            _pesquisarMock.Verify(u => u.ExecutarAsync("óleo", _ct), Times.Once);
        }

        #endregion

        #region AdicionarAsync

        [Fact]
        public async Task AdicionarAsync_DeveEnviarInputAoUseCaseERetornarCreated()
        {
            var request = CriarCreateRequest();
            var retorno = CriarOutput(7);
            _cadastrarMock.Setup(u => u.ExecutarAsync(It.IsAny<CadastrarInsumoInput>(), _ct)).ReturnsAsync(retorno);

            var result = await _sut.AdicionarAsync(request, _cadastrarMock.Object, _ct);

            Assert.Equal(ControllerTestHelpers.LocationPadrao, result.Location);
            AssertMapeado(retorno, result.Value!);
            _cadastrarMock.Verify(u => u.ExecutarAsync(
                new CadastrarInsumoInput(request.Nome, request.Descricao ?? string.Empty, request.ValorUnitario, request.QuantidadeEstoque),
                _ct), Times.Once);
            _urlMock.Verify(u => u.Action(It.Is<UrlActionContext>(c => c.Action == nameof(InsumoController.ObterPorIdAsync))), Times.Once);
        }

        [Fact]
        public async Task AdicionarAsync_DescricaoNula_DeveEnviarStringVazia()
        {
            var request = new InsumoCreateRequest { Nome = "Filtro", Descricao = null, ValorUnitario = 20m, QuantidadeEstoque = 5 };
            _cadastrarMock.Setup(u => u.ExecutarAsync(It.IsAny<CadastrarInsumoInput>(), _ct)).ReturnsAsync(CriarOutput());

            await _sut.AdicionarAsync(request, _cadastrarMock.Object, _ct);

            _cadastrarMock.Verify(u => u.ExecutarAsync(It.Is<CadastrarInsumoInput>(i => i.Descricao == string.Empty), _ct), Times.Once);
        }

        #endregion

        #region AtualizarAsync

        [Fact]
        public async Task AtualizarAsync_Existente_DeveEnviarInputComIdDaRotaERetornarOk()
        {
            var request = CriarUpdateRequest();
            var retorno = CriarOutput(3, "Novo");
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarInsumoInput>(), _ct)).ReturnsAsync(retorno);

            var result = await _sut.AtualizarAsync(3, request, _atualizarMock.Object, _ct);

            var ok = Assert.IsType<Ok<InsumoResponse>>(result.Result);
            AssertMapeado(retorno, ok.Value!);
            _atualizarMock.Verify(u => u.ExecutarAsync(
                new AtualizarInsumoInput(3, request.Nome, request.Descricao ?? string.Empty, request.ValorUnitario, request.Ativo, request.QuantidadeEstoque, request.QuantidadeReservada),
                _ct), Times.Once);
        }

        [Fact]
        public async Task AtualizarAsync_DescricaoNula_DeveEnviarStringVazia()
        {
            var request = new InsumoUpdateRequest { Nome = "Novo", Descricao = null };
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarInsumoInput>(), _ct)).ReturnsAsync(CriarOutput());

            await _sut.AtualizarAsync(1, request, _atualizarMock.Object, _ct);

            _atualizarMock.Verify(u => u.ExecutarAsync(It.Is<AtualizarInsumoInput>(i => i.Descricao == string.Empty), _ct), Times.Once);
        }

        [Fact]
        public async Task AtualizarAsync_Inexistente_DeveRetornarNotFound()
        {
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarInsumoInput>(), _ct)).ReturnsAsync((InsumoOutput?)null);

            var result = await _sut.AtualizarAsync(99, new InsumoUpdateRequest(), _atualizarMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region DeletarAsync

        [Fact]
        public async Task DeletarAsync_Existente_DeveRemoverERetornarNoContent()
        {
            _removerMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(true);

            var result = await _sut.DeletarAsync(1, _removerMock.Object, _ct);

            Assert.IsType<NoContent>(result.Result);
            _removerMock.Verify(u => u.ExecutarAsync(1, _ct), Times.Once);
        }

        [Fact]
        public async Task DeletarAsync_Inexistente_DeveRetornarNotFound()
        {
            _removerMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync(false);

            var result = await _sut.DeletarAsync(99, _removerMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region Estoque e reserva

        [Fact]
        public async Task AdicionarEstoqueAsync_DeveDelegarERetornarOkMapeado()
        {
            var output = CriarOutput();
            _adicionarEstoqueMock.Setup(u => u.ExecutarAsync(1, 5, _ct)).ReturnsAsync(output);

            var result = await _sut.AdicionarEstoqueAsync(1, 5, _adicionarEstoqueMock.Object, _ct);

            AssertQuantidade(output, result.Value!);
            _adicionarEstoqueMock.Verify(u => u.ExecutarAsync(1, 5, _ct), Times.Once);
        }

        [Fact]
        public async Task RetirarEstoqueAsync_DeveDelegarERetornarOkMapeado()
        {
            var output = CriarOutput();
            _retirarEstoqueMock.Setup(u => u.ExecutarAsync(1, 5, _ct)).ReturnsAsync(output);

            var result = await _sut.RetirarEstoqueAsync(1, 5, _retirarEstoqueMock.Object, _ct);

            AssertQuantidade(output, result.Value!);
            _retirarEstoqueMock.Verify(u => u.ExecutarAsync(1, 5, _ct), Times.Once);
        }

        [Fact]
        public async Task AdicionarReservaAsync_DeveDelegarERetornarOkMapeado()
        {
            var output = CriarOutput();
            _adicionarReservaMock.Setup(u => u.ExecutarAsync(1, 2, _ct)).ReturnsAsync(output);

            var result = await _sut.AdicionarReservaAsync(1, 2, _adicionarReservaMock.Object, _ct);

            AssertQuantidade(output, result.Value!);
            _adicionarReservaMock.Verify(u => u.ExecutarAsync(1, 2, _ct), Times.Once);
        }

        [Fact]
        public async Task RetirarReservaAsync_DeveDelegarERetornarOkMapeado()
        {
            var output = CriarOutput();
            _retirarReservaMock.Setup(u => u.ExecutarAsync(1, 2, _ct)).ReturnsAsync(output);

            var result = await _sut.RetirarReservaAsync(1, 2, _retirarReservaMock.Object, _ct);

            AssertQuantidade(output, result.Value!);
            _retirarReservaMock.Verify(u => u.ExecutarAsync(1, 2, _ct), Times.Once);
        }

        #endregion
    }
}
