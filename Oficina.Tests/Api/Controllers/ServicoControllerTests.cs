using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.Servico;
using Oficina.Application.UseCases.Servicos.Dtos;
using Oficina.Application.UseCases.Servicos.Interfaces;

namespace Oficina.Api.Tests.Controllers
{
    public class ServicoControllerTests
    {
        private readonly Mock<ICadastrarServicoUseCase> _cadastrarMock = new();
        private readonly Mock<IAtualizarServicoUseCase> _atualizarMock = new();
        private readonly Mock<IObterServicoPorIdUseCase> _obterPorIdMock = new();
        private readonly Mock<IListarServicosUseCase> _listarMock = new();
        private readonly Mock<IPesquisarServicoUseCase> _pesquisarMock = new();
        private readonly Mock<IRemoverServicoUseCase> _removerMock = new();
        private readonly Mock<IUrlHelper> _urlMock = ControllerTestHelpers.CriarUrlHelperMock();
        private readonly ServicoController _sut;
        private readonly CancellationToken _ct = new CancellationTokenSource().Token;

        public ServicoControllerTests()
        {
            _sut = new ServicoController { Url = _urlMock.Object };
        }

        #region Helpers

        private static ServicoOutput CriarOutput(int id = 1, string nome = "Troca de óleo") =>
            new(id, nome, "Troca de óleo e filtro", 150m, true);

        private static ServicoCreateRequest CriarCreateRequest() => new()
        {
            Nome = "Alinhamento",
            Descricao = "Alinhamento 3D",
            ValorEstipulado = 120m
        };

        private static ServicoUpdateRequest CriarUpdateRequest() => new()
        {
            Nome = "Novo",
            Descricao = "Nova desc",
            ValorEstipulado = 200m,
            Ativo = false
        };

        private static void AssertMapeado(ServicoOutput output, ServicoResponse response)
        {
            Assert.Equal(output.IdServico, response.IdServico);
            Assert.Equal(output.Nome, response.Nome);
            Assert.Equal(output.Descricao, response.Descricao);
            Assert.Equal(output.ValorEstipulado, response.ValorEstipulado);
            Assert.Equal(output.Ativo, response.Ativo);
        }

        #endregion

        #region ObterPorIdAsync

        [Fact]
        public async Task ObterPorIdAsync_Existente_DeveRetornarOk()
        {
            var output = CriarOutput();
            _obterPorIdMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(output);

            var result = await _sut.ObterPorIdAsync(1, _obterPorIdMock.Object, _ct);

            var ok = Assert.IsType<Ok<ServicoResponse>>(result.Result);
            AssertMapeado(output, ok.Value!);
        }

        [Fact]
        public async Task ObterPorIdAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterPorIdMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync((ServicoOutput?)null);

            var result = await _sut.ObterPorIdAsync(99, _obterPorIdMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region ObterTodosAsync

        [Fact]
        public async Task ObterTodosAsync_ComServicos_DeveRetornarTodosMapeados()
        {
            var outputs = new List<ServicoOutput> { CriarOutput(1, "Serviço 1"), CriarOutput(2, "Serviço 2") };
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
            var outputs = new List<ServicoOutput> { CriarOutput(1, "Troca A") };
            _pesquisarMock.Setup(u => u.ExecutarAsync("troca", _ct)).ReturnsAsync(outputs);

            var result = await _sut.PesquisarAsync("troca", _pesquisarMock.Object, _ct);

            var itens = result.Value!.ToList();
            Assert.Single(itens);
            AssertMapeado(outputs[0], itens[0]);
            _pesquisarMock.Verify(u => u.ExecutarAsync("troca", _ct), Times.Once);
        }

        #endregion

        #region AdicionarAsync

        [Fact]
        public async Task AdicionarAsync_DeveEnviarInputAoUseCaseERetornarCreated()
        {
            var request = CriarCreateRequest();
            var retorno = CriarOutput(7, "Alinhamento");
            _cadastrarMock.Setup(u => u.ExecutarAsync(It.IsAny<CadastrarServicoInput>(), _ct)).ReturnsAsync(retorno);

            var result = await _sut.AdicionarAsync(request, _cadastrarMock.Object, _ct);

            Assert.Equal(ControllerTestHelpers.LocationPadrao, result.Location);
            AssertMapeado(retorno, result.Value!);
            _cadastrarMock.Verify(u => u.ExecutarAsync(
                new CadastrarServicoInput(request.Nome, request.Descricao ?? string.Empty, request.ValorEstipulado),
                _ct), Times.Once);
            _urlMock.Verify(u => u.Action(It.Is<UrlActionContext>(c => c.Action == nameof(ServicoController.ObterPorIdAsync))), Times.Once);
        }

        [Fact]
        public async Task AdicionarAsync_DescricaoNula_DeveEnviarStringVazia()
        {
            var request = new ServicoCreateRequest { Nome = "Alinhamento", Descricao = null, ValorEstipulado = 120m };
            _cadastrarMock.Setup(u => u.ExecutarAsync(It.IsAny<CadastrarServicoInput>(), _ct)).ReturnsAsync(CriarOutput());

            await _sut.AdicionarAsync(request, _cadastrarMock.Object, _ct);

            _cadastrarMock.Verify(u => u.ExecutarAsync(It.Is<CadastrarServicoInput>(i => i.Descricao == string.Empty), _ct), Times.Once);
        }

        #endregion

        #region AtualizarAsync

        [Fact]
        public async Task AtualizarAsync_Existente_DeveEnviarInputComIdDaRotaERetornarOk()
        {
            var request = CriarUpdateRequest();
            var retorno = CriarOutput(3, "Novo");
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarServicoInput>(), _ct)).ReturnsAsync(retorno);

            var result = await _sut.AtualizarAsync(3, request, _atualizarMock.Object, _ct);

            var ok = Assert.IsType<Ok<ServicoResponse>>(result.Result);
            AssertMapeado(retorno, ok.Value!);
            _atualizarMock.Verify(u => u.ExecutarAsync(
                new AtualizarServicoInput(3, request.Nome, request.Descricao ?? string.Empty, request.ValorEstipulado, request.Ativo),
                _ct), Times.Once);
        }

        [Fact]
        public async Task AtualizarAsync_DescricaoNula_DeveEnviarStringVazia()
        {
            var request = new ServicoUpdateRequest { Nome = "Novo", Descricao = null, ValorEstipulado = 200m, Ativo = true };
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarServicoInput>(), _ct)).ReturnsAsync(CriarOutput());

            await _sut.AtualizarAsync(1, request, _atualizarMock.Object, _ct);

            _atualizarMock.Verify(u => u.ExecutarAsync(It.Is<AtualizarServicoInput>(i => i.Descricao == string.Empty), _ct), Times.Once);
        }

        [Fact]
        public async Task AtualizarAsync_Inexistente_DeveRetornarNotFound()
        {
            _atualizarMock.Setup(u => u.ExecutarAsync(It.IsAny<AtualizarServicoInput>(), _ct)).ReturnsAsync((ServicoOutput?)null);

            var result = await _sut.AtualizarAsync(99, new ServicoUpdateRequest(), _atualizarMock.Object, _ct);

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
    }
}
