using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.Cliente;
using Oficina.Application.UseCases.Clientes.Dtos;
using Oficina.Application.UseCases.Clientes.Interfaces;

namespace Oficina.Api.Tests.Controllers
{
    public class ClienteControllerTests
    {
        private readonly Mock<ICadastrarClienteUseCase> _cadastrarMock = new();
        private readonly Mock<IAtualizarClienteUseCase> _atualizarMock = new();
        private readonly Mock<IObterClientePorIdUseCase> _obterPorIdMock = new();
        private readonly Mock<IObterClientePorDocumentoUseCase> _obterPorDocumentoMock = new();
        private readonly Mock<IListarClientesUseCase> _listarMock = new();
        private readonly Mock<IRemoverClienteUseCase> _removerMock = new();
        private readonly Mock<Microsoft.AspNetCore.Mvc.IUrlHelper> _urlMock = ControllerTestHelpers.CriarUrlHelperMock();
        private readonly ClienteController _sut;
        private readonly CancellationToken _ct = new CancellationTokenSource().Token;

        public ClienteControllerTests()
        {
            _sut = new ClienteController { Url = _urlMock.Object };
        }

        #region Helpers

        private static ClienteOutput CriarOutput(int id = 1, string nome = "João da Silva") =>
            new(id, nome, "52998224725", "CPF", "joao@email.com", "11987654321");

        private static void AssertMapeado(ClienteOutput output, ClienteResponse response)
        {
            Assert.Equal(output.IdCliente, response.IdCliente);
            Assert.Equal(output.Nome, response.Nome);
            Assert.Equal(output.Documento, response.Documento);
            Assert.Equal(output.TipoDocumento, response.TipoDocumento);
            Assert.Equal(output.Email, response.Email);
            Assert.Equal(output.Telefone, response.Telefone);
        }

        #endregion

        #region ObterPorIdAsync

        [Fact]
        public async Task ObterPorIdAsync_Existente_DeveRetornarOk()
        {
            var output = CriarOutput();
            _obterPorIdMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(output);

            var result = await _sut.ObterPorIdAsync(1, _obterPorIdMock.Object, _ct);

            var ok = Assert.IsType<Ok<ClienteResponse>>(result.Result);
            AssertMapeado(output, ok.Value!);
        }

        [Fact]
        public async Task ObterPorIdAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterPorIdMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync((ClienteOutput?)null);

            var result = await _sut.ObterPorIdAsync(99, _obterPorIdMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region ObterPorDocumentoAsync

        [Fact]
        public async Task ObterPorDocumentoAsync_Existente_DeveRetornarOk()
        {
            var output = CriarOutput();
            _obterPorDocumentoMock.Setup(u => u.ExecutarAsync(output.Documento, _ct)).ReturnsAsync(output);

            var result = await _sut.ObterPorDocumentoAsync(output.Documento, _obterPorDocumentoMock.Object, _ct);

            var ok = Assert.IsType<Ok<ClienteResponse>>(result.Result);
            AssertMapeado(output, ok.Value!);
        }

        [Fact]
        public async Task ObterPorDocumentoAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterPorDocumentoMock.Setup(u => u.ExecutarAsync("000", _ct)).ReturnsAsync((ClienteOutput?)null);

            var result = await _sut.ObterPorDocumentoAsync("000", _obterPorDocumentoMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region ObterTodosAsync

        [Fact]
        public async Task ObterTodosAsync_ComClientes_DeveRetornarTodosMapeados()
        {
            var outputs = new List<ClienteOutput> { CriarOutput(1, "Cliente 1"), CriarOutput(2, "Cliente 2") };
            _listarMock.Setup(u => u.ExecutarAsync(_ct)).ReturnsAsync(outputs);

            var result = await _sut.ObterTodosAsync(_listarMock.Object, _ct);

            var itens = result.Value!.ToList();
            Assert.Equal(2, itens.Count);
            AssertMapeado(outputs[0], itens[0]);
            AssertMapeado(outputs[1], itens[1]);
        }

        [Fact]
        public async Task ObterTodosAsync_SemClientes_DeveRetornarOkVazio()
        {
            _listarMock.Setup(u => u.ExecutarAsync(_ct)).ReturnsAsync(new List<ClienteOutput>());

            var result = await _sut.ObterTodosAsync(_listarMock.Object, _ct);

            Assert.Empty(result.Value!);
        }

        #endregion

        #region AdicionarAsync

        [Fact]
        public async Task AdicionarAsync_DeveEnviarInputAoUseCaseERetornarCreated()
        {
            var request = new ClienteCreateRequest
            {
                Nome = "João da Silva",
                Documento = "52998224725",
                Email = "joao@email.com",
                Telefone = "11987654321"
            };
            var retorno = CriarOutput(7);
            _cadastrarMock.Setup(u => u.ExecutarAsync(It.IsAny<CadastrarClienteInput>(), _ct)).ReturnsAsync(retorno);

            var result = await _sut.AdicionarAsync(request, _cadastrarMock.Object, _ct);

            Assert.Equal(ControllerTestHelpers.LocationPadrao, result.Location);
            AssertMapeado(retorno, result.Value!);
            _cadastrarMock.Verify(u => u.ExecutarAsync(
                new CadastrarClienteInput(request.Nome, request.Documento, request.Email, request.Telefone),
                _ct), Times.Once);
            _urlMock.Verify(u => u.Action(It.Is<UrlActionContext>(c => c.Action == nameof(ClienteController.ObterPorIdAsync))), Times.Once);
        }

        #endregion

        #region AtualizarAsync

        [Fact]
        public async Task AtualizarAsync_Existente_DeveEnviarInputComIdDaRotaERetornarOk()
        {
            var request = new ClienteUpdateRequest { Nome = "Novo Nome", Email = "novo@email.com", Telefone = "11911112222" };
            var retorno = CriarOutput(3, "Novo Nome");
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarClienteInput>(), _ct)).ReturnsAsync(retorno);

            var result = await _sut.AtualizarAsync(3, request, _atualizarMock.Object, _ct);

            var ok = Assert.IsType<Ok<ClienteResponse>>(result.Result);
            AssertMapeado(retorno, ok.Value!);
            _atualizarMock.Verify(u => u.ExecutarAsync(
                new AtualizarClienteInput(3, request.Nome, request.Email, request.Telefone),
                _ct), Times.Once);
        }

        [Fact]
        public async Task AtualizarAsync_Inexistente_DeveRetornarNotFound()
        {
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarClienteInput>(), _ct)).ReturnsAsync((ClienteOutput?)null);

            var result = await _sut.AtualizarAsync(99, new ClienteUpdateRequest(), _atualizarMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region DeletarAsync

        [Fact]
        public async Task DeletarAsync_Existente_DeveRetornarNoContent()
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
    }
}
