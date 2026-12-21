using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.Orcamento;
using Oficina.Application.DTOs;
using Oficina.Application.UseCases.Orcamentos.Dtos;
using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Domain.Enum;

namespace Oficina.Api.Tests.Controllers
{
    public class OrcamentoControllerTests
    {
        private readonly Mock<IObterOrcamentoUseCase> _obterMock = new();
        private readonly Mock<IEnviarOrcamentoUseCase> _enviarMock = new();
        private readonly Mock<IAprovarOrcamentoUseCase> _aprovarMock = new();
        private readonly Mock<IRecusarOrcamentoUseCase> _recusarMock = new();
        private readonly OrcamentoController _sut;
        private readonly CancellationToken _ct = new CancellationTokenSource().Token;

        public OrcamentoControllerTests()
        {
            _sut = new OrcamentoController();

            // PaginaConfirmacaoAsync lê Request.PathBase / Path / QueryString
            var httpContext = ControllerTestHelpers.ConfigurarHttpContext(_sut);
            httpContext.Request.Path = "/api/Orcamento/10/aprovar";
            httpContext.Request.QueryString = new QueryString("?expira=123&assinatura=abc");
        }

        #region Helpers

        private static OrcamentoOutput CriarOrcamento(StatusOs? status = StatusOs.AguardandoAprovacao) => new()
        {
            IdOs = 10,
            Status = status,
            ClienteNome = "João da Silva",
            ClienteEmail = "joao@email.com",
            Placa = "ABC1D23",
            Marca = "Volkswagen",
            Modelo = "Gol",
            Ano = 2020,
            Servicos = [new() { Nome = "Troca de óleo", Quantidade = 1, ValorUnitario = 100m, ValorTotal = 100m }],
            Insumos = [new() { Nome = "Óleo 5W30", Quantidade = 4, ValorUnitario = 12m, ValorTotal = 48m }],
            ValorTotal = 148m
        };

        private static void AssertItem(OrcamentoItemOutput output, OrcamentoItemResponse r)
        {
            Assert.Equal(output.Nome, r.Nome);
            Assert.Equal(output.Quantidade, r.Quantidade);
            Assert.Equal(output.ValorUnitario, r.ValorUnitario);
            Assert.Equal(output.ValorTotal, r.ValorTotal);
        }

        private Task<ContentResult> ConfirmarAsync(bool aprovar, int idOs) =>
            aprovar ? _sut.ConfirmarAprovacaoAsync(idOs, _obterMock.Object, _ct) : _sut.ConfirmarRecusaAsync(idOs, _obterMock.Object, _ct);

        private static void AssertHtmlComConteudo(ContentResult result) =>
            Assert.False(string.IsNullOrWhiteSpace(result.Content));

        #endregion

        #region ObterAsync

        [Fact]
        public async Task ObterAsync_Existente_DeveRetornarOkMapeado()
        {
            var output = CriarOrcamento();
            _obterMock.Setup(s => s.ExecutarAsync(10, _ct)).ReturnsAsync(output);

            var result = await _sut.ObterAsync(10, _obterMock.Object, _ct);

            var ok = Assert.IsType<Ok<OrcamentoResponse>>(result.Result);
            var r = ok.Value!;
            Assert.Equal(output.IdOs, r.IdOs);
            Assert.Equal((int)StatusOs.AguardandoAprovacao, r.IdStatus);
            Assert.Equal(StatusOs.AguardandoAprovacao.ToString(), r.Status);
            Assert.Equal(output.ClienteNome, r.ClienteNome);
            Assert.Equal(output.ClienteEmail, r.ClienteEmail);
            Assert.Equal(output.Placa, r.Placa);
            Assert.Equal(output.Marca, r.Marca);
            Assert.Equal(output.Modelo, r.Modelo);
            Assert.Equal(output.Ano, r.Ano);
            Assert.Equal(output.ValorTotal, r.ValorTotal);
            AssertItem(output.Servicos.Single(), Assert.Single(r.Servicos));
            AssertItem(output.Insumos.Single(), Assert.Single(r.Insumos));
        }

        [Fact]
        public async Task ObterAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterMock.Setup(s => s.ExecutarAsync(99, _ct)).ReturnsAsync((OrcamentoOutput?)null);

            var result = await _sut.ObterAsync(99, _obterMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region EnviarAsync

        [Fact]
        public async Task EnviarAsync_Existente_DeveRetornarOkComLink()
        {
            var link = new LinkAssinadoOutput();
            _enviarMock.Setup(s => s.ExecutarAsync(10, 30, _ct)).ReturnsAsync(link);

            var result = await _sut.EnviarAsync(10, 30, _enviarMock.Object, _ct);

            var ok = Assert.IsType<Ok<LinkAssinadoOutput>>(result.Result);
            Assert.Same(link, ok.Value);
        }

        [Fact]
        public async Task EnviarAsync_SemMinutosValidade_DeveRepassarNulo()
        {
            _enviarMock.Setup(s => s.ExecutarAsync(10, null, _ct)).ReturnsAsync(new LinkAssinadoOutput());

            var result = await _sut.EnviarAsync(10, null, _enviarMock.Object, _ct);

            Assert.IsType<Ok<LinkAssinadoOutput>>(result.Result);
            _enviarMock.Verify(s => s.ExecutarAsync(10, null, _ct), Times.Once);
        }

        [Fact]
        public async Task EnviarAsync_Inexistente_DeveRetornarNotFound()
        {
            _enviarMock.Setup(s => s.ExecutarAsync(99, null, _ct)).ReturnsAsync((LinkAssinadoOutput?)null);

            var result = await _sut.EnviarAsync(99, null, _enviarMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region ConfirmarAprovacaoAsync / ConfirmarRecusaAsync (GET)

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Confirmar_OsInexistente_DeveRetornarPagina404(bool aprovar)
        {
            _obterMock.Setup(s => s.ExecutarAsync(99, _ct)).ReturnsAsync((OrcamentoOutput?)null);

            var result = await ConfirmarAsync(aprovar, 99);

            Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
            AssertHtmlComConteudo(result);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Confirmar_OsNaoAguardandoAprovacao_DeveRetornarPaginaJaRespondida(bool aprovar)
        {
            _obterMock.Setup(s => s.ExecutarAsync(10, _ct)).ReturnsAsync(CriarOrcamento(StatusOs.EmExecucao));

            var result = await ConfirmarAsync(aprovar, 10);

            Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
            AssertHtmlComConteudo(result);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Confirmar_OsAguardandoAprovacao_DeveRetornarPaginaDeConfirmacao(bool aprovar)
        {
            _obterMock.Setup(s => s.ExecutarAsync(10, _ct)).ReturnsAsync(CriarOrcamento(StatusOs.AguardandoAprovacao));

            var result = await ConfirmarAsync(aprovar, 10);

            Assert.True(result.StatusCode is null or StatusCodes.Status200OK);
            AssertHtmlComConteudo(result);
        }

        #endregion

        #region AprovarAsync (POST)

        [Fact]
        public async Task AprovarAsync_Sucesso_DeveRetornarPagina200()
        {
            _aprovarMock.Setup(s => s.ExecutarAsync(10, _ct)).ReturnsAsync(new OrcamentoRespostaOutput(10, 2, null, null, 148m, StatusOs.EmExecucao));

            var result = await _sut.AprovarAsync(10, _aprovarMock.Object, _ct);

            Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
            AssertHtmlComConteudo(result);
        }

        [Fact]
        public async Task AprovarAsync_OsInexistente_DeveRetornarPagina404()
        {
            _aprovarMock.Setup(s => s.ExecutarAsync(99, _ct)).ReturnsAsync((OrcamentoRespostaOutput?)null);

            var result = await _sut.AprovarAsync(99, _aprovarMock.Object, _ct);

            Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        }

        [Fact]
        public async Task AprovarAsync_OperacaoInvalida_DeveRetornarPagina400ComMensagem()
        {
            _aprovarMock.Setup(s => s.ExecutarAsync(10, _ct)).ThrowsAsync(new InvalidOperationException("Falha-aprovacao-xyz"));

            var result = await _sut.AprovarAsync(10, _aprovarMock.Object, _ct);

            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Contains("Falha-aprovacao-xyz", result.Content);
        }

        #endregion

        #region RecusarAsync (POST)

        [Fact]
        public async Task RecusarAsync_Sucesso_DeveRetornarPagina200()
        {
            _recusarMock.Setup(s => s.ExecutarAsync(10, _ct)).ReturnsAsync(new OrcamentoRespostaOutput(10, 2, null, null, 148m, StatusOs.Finalizada));

            var result = await _sut.RecusarAsync(10, _recusarMock.Object, _ct);

            Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
            AssertHtmlComConteudo(result);
        }

        [Fact]
        public async Task RecusarAsync_OsInexistente_DeveRetornarPagina404()
        {
            _recusarMock.Setup(s => s.ExecutarAsync(99, _ct)).ReturnsAsync((OrcamentoRespostaOutput?)null);

            var result = await _sut.RecusarAsync(99, _recusarMock.Object, _ct);

            Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        }

        [Fact]
        public async Task RecusarAsync_OperacaoInvalida_DeveRetornarPagina400ComMensagem()
        {
            _recusarMock.Setup(s => s.ExecutarAsync(10, _ct)).ThrowsAsync(new InvalidOperationException("Falha-recusa-xyz"));

            var result = await _sut.RecusarAsync(10, _recusarMock.Object, _ct);

            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.Contains("Falha-recusa-xyz", result.Content);
        }

        #endregion
    }
}
