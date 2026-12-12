using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.Colaborador;
using Oficina.Application.UseCases.Colaboradores.Dtos;
using Oficina.Application.UseCases.Colaboradores.Interfaces;

namespace Oficina.Api.Tests.Controllers
{
    public class ColaboradorControllerTests
    {
        private readonly Mock<IListarColaboradoresUseCase> _listarMock = new();
        private readonly Mock<IObterColaboradorPorIdUseCase> _obterPorIdMock = new();
        private readonly Mock<ICadastrarColaboradorUseCase> _cadastrarMock = new();
        private readonly Mock<IAtualizarColaboradorUseCase> _atualizarMock = new();
        private readonly Mock<IRemoverColaboradorUseCase> _removerMock = new();
        private readonly Mock<IUrlHelper> _urlMock = ControllerTestHelpers.CriarUrlHelperMock();
        private readonly ColaboradorController _sut;
        private readonly CancellationToken _ct = new CancellationTokenSource().Token;

        public ColaboradorControllerTests()
        {
            _sut = new ColaboradorController { Url = _urlMock.Object };
        }

        #region Helpers

        // IdUsuario fica com o valor padrão (não sei o tipo) e é sempre comparado por igualdade com a origem.
        private static ColaboradorOutput CriarOutput(int id = 1, string nome = "Carlos Souza") => new(
            IdColaborador: id,
            Nome: nome,
            Cpf: "52998224725",
            Email: "carlos@oficina.com",
            Ativo: true,
            IdDepartamento: 2,
            IdUsuario: default);

        private static void AssertMapeado(ColaboradorOutput output, ColaboradorResponse r)
        {
            Assert.Equal(output.IdColaborador, r.IdColaborador);
            Assert.Equal(output.Nome, r.Nome);
            Assert.Equal(output.Cpf, r.Cpf);
            Assert.Equal(output.Email, r.Email);
            Assert.Equal(output.Ativo, r.Ativo);
            Assert.Equal(output.IdDepartamento, r.IdDepartamento);
            Assert.Equal(output.IdUsuario, r.IdUsuario);
        }

        #endregion

        #region ObterTodosAsync

        [Fact]
        public async Task ObterTodosAsync_ComColaboradores_DeveRetornarTodosMapeados()
        {
            var outputs = new List<ColaboradorOutput> { CriarOutput(1, "Colaborador 1"), CriarOutput(2, "Colaborador 2") };
            _listarMock.Setup(u => u.ExecutarAsync(_ct)).ReturnsAsync(outputs);

            var result = await _sut.ObterTodosAsync(_listarMock.Object, _ct);

            var itens = result.Value!.ToList();
            Assert.Equal(2, itens.Count);
            AssertMapeado(outputs[0], itens[0]);
            AssertMapeado(outputs[1], itens[1]);
        }

        [Fact]
        public async Task ObterTodosAsync_SemColaboradores_DeveRetornarOkVazio()
        {
            _listarMock.Setup(u => u.ExecutarAsync(_ct)).ReturnsAsync(new List<ColaboradorOutput>());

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

            var ok = Assert.IsType<Ok<ColaboradorResponse>>(result.Result);
            AssertMapeado(output, ok.Value!);
        }

        [Fact]
        public async Task ObterPorIdAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterPorIdMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync((ColaboradorOutput?)null);

            var result = await _sut.ObterPorIdAsync(99, _obterPorIdMock.Object, _ct);

            var notFound = Assert.IsType<NotFound<string>>(result.Result);
            Assert.Equal("Colaborador não encontrado.", notFound.Value);
        }

        #endregion

        #region AdicionarAsync

        [Fact]
        public async Task AdicionarAsync_DeveEnviarInputAoUseCaseERetornarCreated()
        {
            var request = new ColaboradorCreateRequest
            {
                Nome = "Carlos Souza",
                Cpf = "52998224725",
                Email = "carlos@oficina.com",
                IdDepartamento = 2
            };
            var input = new CadastrarColaboradorInput(
                request.Nome, request.Cpf, request.Email, request.IdDepartamento, request.IdUsuario);
            var retorno = CriarOutput(7);
            _cadastrarMock.Setup(u => u.ExecutarAsync(input, _ct)).ReturnsAsync(retorno);

            var result = await _sut.AdicionarAsync(request, _cadastrarMock.Object, _ct);

            Assert.Equal(ControllerTestHelpers.LocationPadrao, result.Location);
            AssertMapeado(retorno, result.Value!);
            _cadastrarMock.Verify(u => u.ExecutarAsync(input, _ct), Times.Once);
            _urlMock.Verify(u => u.Action(It.Is<UrlActionContext>(c => c.Action == nameof(ColaboradorController.ObterPorIdAsync))), Times.Once);
        }

        #endregion

        #region AtualizarAsync

        [Fact]
        public async Task AtualizarAsync_Existente_DeveEnviarInputComIdDaRotaERetornarOk()
        {
            var request = new ColaboradorUpdateRequest
            {
                Nome = "Novo Nome",
                Email = "novo@oficina.com",
                IdDepartamento = 3,
                Ativo = false
            };
            var input = new AtualizarColaboradorInput(
                3, request.Nome, request.Email, request.IdDepartamento, request.IdUsuario, request.Ativo);
            var retorno = CriarOutput(3, "Novo Nome");
            _atualizarMock.Setup(u => u.ExecutarAsync(input, _ct)).ReturnsAsync(retorno);

            var result = await _sut.AtualizarAsync(3, request, _atualizarMock.Object, _ct);

            var ok = Assert.IsType<Ok<ColaboradorResponse>>(result.Result);
            AssertMapeado(retorno, ok.Value!);
            _atualizarMock.Verify(u => u.ExecutarAsync(input, _ct), Times.Once);
        }

        [Fact]
        public async Task AtualizarAsync_Inexistente_DeveRetornarNotFound()
        {
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarColaboradorInput>(), _ct))
                .ReturnsAsync((ColaboradorOutput?)null);
            var request = new ColaboradorUpdateRequest { Nome = "Nome Teste", Email = "emailTeste@teste.com" };

            var result = await _sut.AtualizarAsync(99, request, _atualizarMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region DeletarAsync

        [Fact]
        public async Task DeletarAsync_Inexistente_DeveRetornarNotFound()
        {
            _removerMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync(false);

            var result = await _sut.DeletarAsync(99, _removerMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        [Fact]
        public async Task DeletarAsync_Existente_DeveRetornarNoContent()
        {
            _removerMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(true);

            var result = await _sut.DeletarAsync(1, _removerMock.Object, _ct);

            Assert.IsType<NoContent>(result.Result);
            _removerMock.Verify(u => u.ExecutarAsync(1, _ct), Times.Once);
        }

        [Fact]
        public async Task DeletarAsync_ComRegistrosVinculados_DeveRetornarProblemaConflict()
        {
            _removerMock.Setup(u => u.ExecutarAsync(1, _ct))
                .ThrowsAsync(new InvalidOperationException("Colaborador possui registros vinculados."));

            var result = await _sut.DeletarAsync(1, _removerMock.Object, _ct);

            var problem = Assert.IsType<ProblemHttpResult>(result.Result);
            Assert.Equal(StatusCodes.Status409Conflict, problem.StatusCode);
            Assert.Equal("Colaborador possui registros vinculados.", problem.ProblemDetails.Detail);
        }

        #endregion
    }
}