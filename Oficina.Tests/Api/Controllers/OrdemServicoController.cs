using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.OrdemServico;
using Oficina.Application.UseCases.OrdensServico.Dtos;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Domain.Enum;

namespace Oficina.Api.Tests.Controllers
{
    public class OrdemServicoControllerTests
    {
        private readonly Mock<IListarOrdemServicoUseCase> _listarMock = new();
        private readonly Mock<IObterOrdemServicoPorIdUseCase> _obterPorIdMock = new();
        private readonly Mock<IListarOrdemServicoPorVeiculoUseCase> _listarPorVeiculoMock = new();
        private readonly Mock<IObterTempoMedioExecucaoUseCase> _tempoMedioMock = new();
        private readonly Mock<ICadastrarOrdemServicoUseCase> _cadastrarMock = new();
        private readonly Mock<IAtualizarOrdemServicoUseCase> _atualizarMock = new();
        private readonly Mock<IObterHistoricoStatusOrdemServicoUseCase> _historicoMock = new();
        private readonly Mock<IAlterarStatusOrdemServicoUseCase> _alterarStatusMock = new();
        private readonly Mock<IListarServicosDaOrdemServicoUseCase> _listarServicosMock = new();
        private readonly Mock<IAdicionarServicoNaOrdemServicoUseCase> _adicionarServicoMock = new();
        private readonly Mock<IAlterarQuantidadeServicoDaOrdemServicoUseCase> _alterarQuantidadeServicoMock = new();
        private readonly Mock<IRemoverServicoDaOrdemServicoUseCase> _removerServicoMock = new();
        private readonly Mock<IListarInsumosDaOrdemServicoUseCase> _listarInsumosMock = new();
        private readonly Mock<IAdicionarInsumoNaOrdemServicoUseCase> _adicionarInsumoMock = new();
        private readonly Mock<IAlterarQuantidadeInsumoDaOrdemServicoUseCase> _alterarQuantidadeInsumoMock = new();
        private readonly Mock<IRemoverInsumoDaOrdemServicoUseCase> _removerInsumoMock = new();
        private readonly Mock<IRemoverOrdemServicoUseCase> _removerMock = new();

        private readonly Mock<IUrlHelper> _urlMock = ControllerTestHelpers.CriarUrlHelperMock();
        private readonly OrdemServicoController _sut;
        private readonly CancellationToken _ct = new CancellationTokenSource().Token;

        public OrdemServicoControllerTests()
        {
            _sut = new OrdemServicoController { Url = _urlMock.Object };
        }

        #region Helpers

        private static OrdemServicoOutput CriarOs(int id = 1) => new(id, 2, null, null, 150.5m, StatusOs.AguardandoAprovacao);

        private static OrdemServicoServicoOutput CriarOsServico(int id = 1) => new(id, 10, 5, 2, 50m, 100m);

        private static OrdemServicoInsumoOutput CriarOsInsumo(int id = 1) => new(id, 10, 6, 3, 20m, 60m);

        private static void AssertOs(OrdemServicoOutput output, OrdemServicoResponse r)
        {
            Assert.Equal(output.IdOs, r.IdOs);
            Assert.Equal(output.IdVeiculo, r.IdVeiculo);
            Assert.Equal(output.DataInicio, r.DataInicio);
            Assert.Equal(output.DataFim, r.DataFim);
            Assert.Equal(output.Valor, r.Valor);
            Assert.Equal((int?)output.Status, r.IdStatus);
            Assert.Equal(output.Status?.ToString(), r.Status);
        }

        private static void AssertOsServico(OrdemServicoServicoOutput output, OrdemServicoServicoResponse r)
        {
            Assert.Equal(output.IdOsServico, r.IdOsServico);
            Assert.Equal(output.IdOs, r.IdOs);
            Assert.Equal(output.IdServico, r.IdServico);
            Assert.Equal(output.Quantidade, r.Quantidade);
            Assert.Equal(output.ValorCobrado, r.ValorCobrado);
            Assert.Equal(output.ValorTotal, r.ValorTotal);
        }

        private static void AssertOsInsumo(OrdemServicoInsumoOutput output, OrdemServicoInsumoResponse r)
        {
            Assert.Equal(output.IdOsInsumo, r.IdOsInsumo);
            Assert.Equal(output.IdOs, r.IdOs);
            Assert.Equal(output.IdInsumo, r.IdInsumo);
            Assert.Equal(output.Quantidade, r.Quantidade);
            Assert.Equal(output.ValorCobrado, r.ValorCobrado);
            Assert.Equal(output.ValorTotal, r.ValorTotal);
        }

        #endregion

        #region Consultas de OS

        [Fact]
        public async Task ObterTodosAsync_DeveRetornarTodasMapeadas()
        {
            var outputs = new List<OrdemServicoOutput> { CriarOs(1), CriarOs(2) };
            _listarMock.Setup(u => u.ExecutarAsync(_ct)).ReturnsAsync(outputs);

            var result = await _sut.ObterTodosAsync(_listarMock.Object, _ct);

            var itens = result.Value!.ToList();
            Assert.Equal(2, itens.Count);
            AssertOs(outputs[0], itens[0]);
            AssertOs(outputs[1], itens[1]);
        }

        [Fact]
        public async Task ObterPorIdAsync_Existente_DeveRetornarOk()
        {
            var output = CriarOs();
            _obterPorIdMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(output);

            var result = await _sut.ObterPorIdAsync(1, _obterPorIdMock.Object, _ct);

            var ok = Assert.IsType<Ok<OrdemServicoResponse>>(result.Result);
            AssertOs(output, ok.Value!);
        }

        [Fact]
        public async Task ObterPorIdAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterPorIdMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync((OrdemServicoOutput?)null);

            var result = await _sut.ObterPorIdAsync(99, _obterPorIdMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        [Fact]
        public async Task ObterPorVeiculoAsync_DeveRetornarOsDoVeiculo()
        {
            var outputs = new List<OrdemServicoOutput> { CriarOs(1) };
            _listarPorVeiculoMock.Setup(u => u.ExecutarAsync(2, _ct)).ReturnsAsync(outputs);

            var result = await _sut.ObterPorVeiculoAsync(2, _listarPorVeiculoMock.Object, _ct);

            var itens = result.Value!.ToList();
            Assert.Single(itens);
            AssertOs(outputs[0], itens[0]);
        }

        #endregion

        #region ObterTempoMedioExecucaoAsync

        [Fact]
        public async Task ObterTempoMedioExecucaoAsync_ComTempo_DeveRetornarOkComHorasArredondadas()
        {
            var inicio = new DateOnly(2025, 1, 1);
            var fim = new DateOnly(2025, 1, 31);
            var output = new TempoMedioExecucaoOutput(3, TimeSpan.FromMinutes(100));
            _tempoMedioMock.Setup(u => u.ExecutarAsync(inicio, fim, 5, _ct)).ReturnsAsync(output);

            var result = await _sut.ObterTempoMedioExecucaoAsync(inicio, fim, 5, _tempoMedioMock.Object, _ct);

            var ok = Assert.IsType<Ok<TempoMedioExecucaoResponse>>(result.Result);
            Assert.Equal(3, ok.Value!.QuantidadeOrdens);
            Assert.Equal(output.TempoMedio, ok.Value.TempoMedio);
            Assert.Equal((double?)1.67, ok.Value.TempoMedioEmHoras); // 100 min = 1,6666h -> 1,67
        }

        [Fact]
        public async Task ObterTempoMedioExecucaoAsync_SemTempo_DeveRetornarHorasNulas()
        {
            var output = new TempoMedioExecucaoOutput(0, null);
            _tempoMedioMock.Setup(u => u.ExecutarAsync(null, null, null, _ct)).ReturnsAsync(output);

            var result = await _sut.ObterTempoMedioExecucaoAsync(null, null, null, _tempoMedioMock.Object, _ct);

            var ok = Assert.IsType<Ok<TempoMedioExecucaoResponse>>(result.Result);
            Assert.Null(ok.Value!.TempoMedio);
            Assert.Null(ok.Value.TempoMedioEmHoras);
        }

        [Fact]
        public async Task ObterTempoMedioExecucaoAsync_ServicoInexistente_DeveRetornarNotFound()
        {
            _tempoMedioMock
                .Setup(u => u.ExecutarAsync(null, null, 99, _ct))
                .ReturnsAsync((TempoMedioExecucaoOutput?)null);

            var result = await _sut.ObterTempoMedioExecucaoAsync(null, null, 99, _tempoMedioMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region AdicionarAsync / AtualizarAsync

        [Fact]
        public async Task AdicionarAsync_DeveEnviarVeiculoERetornarCreated()
        {
            var retorno = CriarOs(7);
            _cadastrarMock.Setup(u => u.ExecutarAsync(2, _ct)).ReturnsAsync(retorno);

            var result = await _sut.AdicionarAsync(new OrdemServicoRequest { IdVeiculo = 2 }, _cadastrarMock.Object, _ct);

            Assert.Equal(ControllerTestHelpers.LocationPadrao, result.Location);
            AssertOs(retorno, result.Value!);
            _cadastrarMock.Verify(u => u.ExecutarAsync(2, _ct), Times.Once);
            _urlMock.Verify(u => u.Action(It.Is<UrlActionContext>(c => c.Action == nameof(OrdemServicoController.ObterPorIdAsync))), Times.Once);
        }

        [Fact]
        public async Task AtualizarAsync_Existente_DeveEnviarIdDaRotaERetornarOk()
        {
            var retorno = CriarOs(3);
            _atualizarMock.Setup(u => u.ExecutarAsync(3, 8, _ct)).ReturnsAsync(retorno);

            var result = await _sut.AtualizarAsync(3, new OrdemServicoRequest { IdVeiculo = 8 }, _atualizarMock.Object, _ct);

            var ok = Assert.IsType<Ok<OrdemServicoResponse>>(result.Result);
            AssertOs(retorno, ok.Value!);
        }

        [Fact]
        public async Task AtualizarAsync_Inexistente_DeveRetornarNotFound()
        {
            _atualizarMock.Setup(u => u.ExecutarAsync(99, 1, _ct)).ReturnsAsync((OrdemServicoOutput?)null);

            var result = await _sut.AtualizarAsync(99, new OrdemServicoRequest { IdVeiculo = 1 }, _atualizarMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region Status

        [Fact]
        public async Task ObterHistoricoStatusAsync_Existente_DeveRetornarOkMapeado()
        {
            var historico = new List<OrdemServicoStatusOutput> { new(1, 1, StatusOs.Recebida, 9, default) };
            _historicoMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(historico);

            var result = await _sut.ObterHistoricoStatusAsync(1, _historicoMock.Object, _ct);

            var ok = Assert.IsType<Ok<IEnumerable<OrdemServicoStatusResponse>>>(result.Result);
            var item = Assert.Single(ok.Value!);
            Assert.Equal(historico[0].IdOsStatus, item.IdOsStatus);
            Assert.Equal((int)historico[0].Status, item.IdStatus);
            Assert.Equal(historico[0].Status.ToString(), item.Status);
            Assert.Equal(historico[0].IdColaborador, item.IdColaborador);
            Assert.Equal(historico[0].DataInclusao, item.DataInclusao);
        }

        [Fact]
        public async Task ObterHistoricoStatusAsync_Inexistente_DeveRetornarNotFound()
        {
            _historicoMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync((IReadOnlyList<OrdemServicoStatusOutput>?)null);

            var result = await _sut.ObterHistoricoStatusAsync(99, _historicoMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        [Fact]
        public async Task AlterarStatusAsync_Existente_DeveRetornarOk()
        {
            var retorno = CriarOs(1);
            _alterarStatusMock.Setup(u => u.ExecutarAsync(1, 4, _ct)).ReturnsAsync(retorno);

            var result = await _sut.AlterarStatusAsync(1, new AlterarStatusRequest { IdStatus = 4 }, _alterarStatusMock.Object, _ct);

            var ok = Assert.IsType<Ok<OrdemServicoResponse>>(result.Result);
            AssertOs(retorno, ok.Value!);
        }

        [Fact]
        public async Task AlterarStatusAsync_Inexistente_DeveRetornarNotFound()
        {
            _alterarStatusMock.Setup(u => u.ExecutarAsync(99, 4, _ct)).ReturnsAsync((OrdemServicoOutput?)null);

            var result = await _sut.AlterarStatusAsync(99, new AlterarStatusRequest { IdStatus = 4 }, _alterarStatusMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region Serviços da OS

        [Fact]
        public async Task ObterServicosAsync_Existente_DeveRetornarOkMapeado()
        {
            var servicos = new List<OrdemServicoServicoOutput> { CriarOsServico() };
            _listarServicosMock.Setup(u => u.ExecutarAsync(10, _ct)).ReturnsAsync(servicos);

            var result = await _sut.ObterServicosAsync(10, _listarServicosMock.Object, _ct);

            var ok = Assert.IsType<Ok<IEnumerable<OrdemServicoServicoResponse>>>(result.Result);
            AssertOsServico(servicos[0], Assert.Single(ok.Value!));
        }

        [Fact]
        public async Task ObterServicosAsync_Inexistente_DeveRetornarNotFound()
        {
            _listarServicosMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync((IReadOnlyList<OrdemServicoServicoOutput>?)null);

            var result = await _sut.ObterServicosAsync(99, _listarServicosMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        [Fact]
        public async Task AdicionarServicoAsync_Existente_DeveRetornarCreated()
        {
            var retorno = CriarOsServico();
            _adicionarServicoMock.Setup(u => u.ExecutarAsync(10, 5, 2, _ct)).ReturnsAsync(retorno);

            var result = await _sut.AdicionarServicoAsync(10, new AdicionarServicoRequest { IdServico = 5, Quantidade = 2 }, _adicionarServicoMock.Object, _ct);

            var created = Assert.IsType<Created<OrdemServicoServicoResponse>>(result.Result);
            Assert.Equal(ControllerTestHelpers.LocationPadrao, created.Location);
            AssertOsServico(retorno, created.Value!);
            _urlMock.Verify(u => u.Action(It.Is<UrlActionContext>(c => c.Action == nameof(OrdemServicoController.ObterServicosAsync))), Times.Once);
        }

        [Fact]
        public async Task AdicionarServicoAsync_OsInexistente_DeveRetornarNotFound()
        {
            _adicionarServicoMock.Setup(u => u.ExecutarAsync(99, 5, 2, _ct)).ReturnsAsync((OrdemServicoServicoOutput?)null);

            var result = await _sut.AdicionarServicoAsync(99, new AdicionarServicoRequest { IdServico = 5, Quantidade = 2 }, _adicionarServicoMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        [Fact]
        public async Task AlterarQuantidadeServicoAsync_Existente_DeveRetornarOk()
        {
            var retorno = CriarOsServico();
            _alterarQuantidadeServicoMock.Setup(u => u.ExecutarAsync(10, 1, 4, _ct)).ReturnsAsync(retorno);

            var result = await _sut.AlterarQuantidadeServicoAsync(10, 1, new AlterarQuantidadeServicoRequest { Quantidade = 4 }, _alterarQuantidadeServicoMock.Object, _ct);

            var ok = Assert.IsType<Ok<OrdemServicoServicoResponse>>(result.Result);
            AssertOsServico(retorno, ok.Value!);
        }

        [Fact]
        public async Task AlterarQuantidadeServicoAsync_Inexistente_DeveRetornarNotFound()
        {
            _alterarQuantidadeServicoMock.Setup(u => u.ExecutarAsync(10, 99, 4, _ct)).ReturnsAsync((OrdemServicoServicoOutput?)null);

            var result = await _sut.AlterarQuantidadeServicoAsync(10, 99, new AlterarQuantidadeServicoRequest { Quantidade = 4 }, _alterarQuantidadeServicoMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        [Fact]
        public async Task RemoverServicoAsync_DeveDelegarERetornarNoContent()
        {
            var result = await _sut.RemoverServicoAsync(10, 1, _removerServicoMock.Object, _ct);

            Assert.IsType<NoContent>(result);
            _removerServicoMock.Verify(u => u.ExecutarAsync(10, 1, _ct), Times.Once);
        }

        #endregion

        #region Insumos da OS

        [Fact]
        public async Task ObterInsumosAsync_Existente_DeveRetornarOkMapeado()
        {
            var insumos = new List<OrdemServicoInsumoOutput> { CriarOsInsumo() };
            _listarInsumosMock.Setup(u => u.ExecutarAsync(10, _ct)).ReturnsAsync(insumos);

            var result = await _sut.ObterInsumosAsync(10, _listarInsumosMock.Object, _ct);

            var ok = Assert.IsType<Ok<IEnumerable<OrdemServicoInsumoResponse>>>(result.Result);
            AssertOsInsumo(insumos[0], Assert.Single(ok.Value!));
        }

        [Fact]
        public async Task ObterInsumosAsync_Inexistente_DeveRetornarNotFound()
        {
            _listarInsumosMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync((IReadOnlyList<OrdemServicoInsumoOutput>?)null);

            var result = await _sut.ObterInsumosAsync(99, _listarInsumosMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        [Fact]
        public async Task AdicionarInsumoAsync_Existente_DeveRetornarCreated()
        {
            var retorno = CriarOsInsumo();
            _adicionarInsumoMock.Setup(u => u.ExecutarAsync(10, 6, 3, _ct)).ReturnsAsync(retorno);

            var result = await _sut.AdicionarInsumoAsync(10, new AdicionarInsumoRequest { IdInsumo = 6, Quantidade = 3 }, _adicionarInsumoMock.Object, _ct);

            var created = Assert.IsType<Created<OrdemServicoInsumoResponse>>(result.Result);
            Assert.Equal(ControllerTestHelpers.LocationPadrao, created.Location);
            AssertOsInsumo(retorno, created.Value!);
            _urlMock.Verify(u => u.Action(It.Is<UrlActionContext>(c => c.Action == nameof(OrdemServicoController.ObterInsumosAsync))), Times.Once);
        }

        [Fact]
        public async Task AdicionarInsumoAsync_OsInexistente_DeveRetornarNotFound()
        {
            _adicionarInsumoMock.Setup(u => u.ExecutarAsync(99, 6, 3, _ct)).ReturnsAsync((OrdemServicoInsumoOutput?)null);

            var result = await _sut.AdicionarInsumoAsync(99, new AdicionarInsumoRequest { IdInsumo = 6, Quantidade = 3 }, _adicionarInsumoMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        [Fact]
        public async Task AlterarQuantidadeInsumoAsync_Existente_DeveRetornarOk()
        {
            var retorno = CriarOsInsumo();
            _alterarQuantidadeInsumoMock.Setup(u => u.ExecutarAsync(10, 1, 5, _ct)).ReturnsAsync(retorno);

            var result = await _sut.AlterarQuantidadeInsumoAsync(10, 1, new AlterarQuantidadeInsumoRequest { Quantidade = 5 }, _alterarQuantidadeInsumoMock.Object, _ct);

            var ok = Assert.IsType<Ok<OrdemServicoInsumoResponse>>(result.Result);
            AssertOsInsumo(retorno, ok.Value!);
        }

        [Fact]
        public async Task AlterarQuantidadeInsumoAsync_Inexistente_DeveRetornarNotFound()
        {
            _alterarQuantidadeInsumoMock.Setup(u => u.ExecutarAsync(10, 99, 5, _ct)).ReturnsAsync((OrdemServicoInsumoOutput?)null);

            var result = await _sut.AlterarQuantidadeInsumoAsync(10, 99, new AlterarQuantidadeInsumoRequest { Quantidade = 5 }, _alterarQuantidadeInsumoMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        [Fact]
        public async Task RemoverInsumoAsync_DeveDelegarERetornarNoContent()
        {
            var result = await _sut.RemoverInsumoAsync(10, 1, _removerInsumoMock.Object, _ct);

            Assert.IsType<NoContent>(result);
            _removerInsumoMock.Verify(u => u.ExecutarAsync(10, 1, _ct), Times.Once);
        }

        #endregion

        #region DeletarAsync

        [Fact]
        public async Task DeletarAsync_Inexistente_DeveRetornarNotFoundENaoRemover()
        {
            _removerMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync(false);

            var result = await _sut.DeletarAsync(99, _removerMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        [Fact]
        public async Task DeletarAsync_Existente_DeveRemoverERetornarNoContent()
        {
            _removerMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(true);

            var result = await _sut.DeletarAsync(1, _removerMock.Object, _ct);

            Assert.IsType<NoContent>(result.Result);
        }

        [Fact]
        public async Task DeletarAsync_StatusNaoPermiteRemocao_DeveRetornarProblemaConflict()
        {
            _removerMock.Setup(u => u.ExecutarAsync(1, _ct)).ThrowsAsync(new InvalidOperationException("OS em execução não pode ser removida."));

            var result = await _sut.DeletarAsync(1, _removerMock.Object, _ct);

            var problem = Assert.IsType<ProblemHttpResult>(result.Result);
            Assert.Equal(StatusCodes.Status409Conflict, problem.StatusCode);
            Assert.Equal("OS em execução não pode ser removida.", problem.ProblemDetails.Detail);
        }

        #endregion
    }
}
