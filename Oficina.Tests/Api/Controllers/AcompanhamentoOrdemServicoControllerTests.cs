using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.AcompanhamentoOrdemServico;
using Oficina.Application.DTOs;
using Oficina.Application.Templates;
using Oficina.Application.UseCases.Acompanhamento.Dtos;
using Oficina.Application.UseCases.Acompanhamento.Interfaces;
using Oficina.Domain.Enum;

namespace Oficina.Api.Tests.Controllers
{
    public class AcompanhamentoOrdemServicoControllerTests
    {
        private readonly Mock<IObterAcompanhamentoOrdemServicoUseCase> _obterMock = new();
        private readonly Mock<IEnviarAcompanhamentoOrdemServicoUseCase> _enviarMock = new();
        private readonly AcompanhamentoOrdemServicoController _sut;
        private readonly CancellationToken _ct = new CancellationTokenSource().Token;

        public AcompanhamentoOrdemServicoControllerTests()
        {
            _sut = new AcompanhamentoOrdemServicoController();
        }

        #region Helpers

        private static AcompanhamentoOrdemServicoOutput CriarOutput(StatusOs? status = StatusOs.EmExecucao, bool orcamentoRecusado = false) => new()
        {
            IdOs = 10,
            Status = status,
            OrcamentoRecusado = orcamentoRecusado,
            ClienteNome = "João da Silva",
            ClienteEmail = "joao@email.com",
            Placa = "ABC1D23",
            Marca = "Volkswagen",
            Modelo = "Gol",
            Ano = 2020,
            DataInicio = new DateTime(2026, 10, 28, 13, 0, 0),
            ValorTotal = 148m,
            Etapas =
            [
                new() { Status = StatusOs.Recebida, Situacao = SituacaoEtapa.Concluida, Data = new DateTime(2026, 10, 27, 12, 0, 0) },
                new() { Status = StatusOs.EmExecucao, Situacao = SituacaoEtapa.Atual, Data = new DateTime(2026, 10, 28, 13, 0, 0) },
                new() { Status = StatusOs.Finalizada, Situacao = SituacaoEtapa.Pendente }
            ]
        };

        private async Task<AcompanhamentoOrdemServicoResponse> ObterResponse(AcompanhamentoOrdemServicoOutput output)
        {
            _obterMock.Setup(s => s.ExecutarAsync(10, _ct)).ReturnsAsync(output);
            var result = await _sut.ObterAsync(10, _obterMock.Object, _ct);
            return Assert.IsType<Ok<AcompanhamentoOrdemServicoResponse>>(result.Result).Value!;
        }

        #endregion

        #region ObterAsync

        [Fact]
        public async Task ObterAsync_Existente_DeveRetornarOkMapeado()
        {
            var output = CriarOutput();

            var r = await ObterResponse(output);

            Assert.Equal(output.IdOs, r.IdOs);
            Assert.Equal((int)StatusOs.EmExecucao, r.IdStatus);
            Assert.Equal("Em execução", r.Status);
            Assert.Equal(TemplatesAcompanhamentoOrdemServico.DescricaoStatus(StatusOs.EmExecucao), r.DescricaoStatus);
            Assert.Equal(output.ClienteNome, r.ClienteNome);
            Assert.Equal(output.Placa, r.Placa);
            Assert.Equal(output.Marca, r.Marca);
            Assert.Equal(output.Modelo, r.Modelo);
            Assert.Equal(output.Ano, r.Ano);
            Assert.Equal(output.DataInicio, r.DataInicio);
            Assert.Equal(output.DataFim, r.DataFim);
            Assert.Equal(output.ValorTotal, r.ValorTotal);

            var etapas = r.Etapas.ToList();
            Assert.Equal(output.Etapas.Count, etapas.Count);
            for (var i = 0; i < etapas.Count; i++)
            {
                Assert.Equal((int)output.Etapas[i].Status, etapas[i].IdStatus);
                Assert.Equal(TemplatesAcompanhamentoOrdemServico.NomeStatus(output.Etapas[i].Status), etapas[i].Nome);
                Assert.Equal(output.Etapas[i].Situacao.ToString(), etapas[i].Situacao);
                Assert.Equal(output.Etapas[i].Data, etapas[i].Data);
            }
        }

        [Fact]
        public async Task ObterAsync_OrcamentoRecusado_DeveUsarDescricaoDeRecusa()
        {
            var r = await ObterResponse(CriarOutput(StatusOs.Finalizada, orcamentoRecusado: true));

            Assert.Equal("Finalizada", r.Status);
            Assert.Equal(TemplatesAcompanhamentoOrdemServico.DescricaoOrcamentoRecusado, r.DescricaoStatus);
        }

        [Fact]
        public async Task ObterAsync_OsSemStatus_DeveRetornarStatusEDescricaoNulos()
        {
            var r = await ObterResponse(CriarOutput(status: null));

            Assert.Null(r.IdStatus);
            Assert.Null(r.Status);
            Assert.Null(r.DescricaoStatus);
        }

        [Fact]
        public async Task ObterAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterMock.Setup(s => s.ExecutarAsync(99, _ct)).ReturnsAsync((AcompanhamentoOrdemServicoOutput?)null);

            var result = await _sut.ObterAsync(99, _obterMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region EnviarAsync

        [Fact]
        public async Task EnviarAsync_Existente_DeveRetornarOkComLink()
        {
            var link = new LinkAssinadoOutput();
            _enviarMock.Setup(s => s.ExecutarAsync(10, 60, _ct)).ReturnsAsync(link);

            var result = await _sut.EnviarAsync(10, 60, _enviarMock.Object, _ct);

            var ok = Assert.IsType<Ok<LinkAssinadoOutput>>(result.Result);
            Assert.Same(link, ok.Value);
        }

        [Fact]
        public async Task EnviarAsync_Inexistente_DeveRetornarNotFound()
        {
            _enviarMock.Setup(s => s.ExecutarAsync(99, null, _ct)).ReturnsAsync((LinkAssinadoOutput?)null);

            var result = await _sut.EnviarAsync(99, null, _enviarMock.Object, _ct);

            Assert.IsType<NotFound<string>>(result.Result);
        }

        #endregion

        #region VisualizarAsync

        [Fact]
        public async Task VisualizarAsync_Existente_DeveRetornarPaginaHtml()
        {
            _obterMock.Setup(s => s.ExecutarAsync(10, _ct)).ReturnsAsync(CriarOutput());

            var result = await _sut.VisualizarAsync(10, _obterMock.Object, _ct);

            Assert.True(result.StatusCode is null or StatusCodes.Status200OK);
            Assert.False(string.IsNullOrWhiteSpace(result.Content));
        }

        [Fact]
        public async Task VisualizarAsync_Inexistente_DeveRetornarPagina404()
        {
            _obterMock.Setup(s => s.ExecutarAsync(99, _ct)).ReturnsAsync((AcompanhamentoOrdemServicoOutput?)null);

            var result = await _sut.VisualizarAsync(99, _obterMock.Object, _ct);

            Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
            Assert.False(string.IsNullOrWhiteSpace(result.Content));
        }

        [Fact]
        public async Task VisualizarAsync_OperacaoInvalida_DeveRetornarPagina400()
        {
            _obterMock.Setup(s => s.ExecutarAsync(10, _ct)).ThrowsAsync(new InvalidOperationException("erro"));

            var result = await _sut.VisualizarAsync(10, _obterMock.Object, _ct);

            Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
            Assert.False(string.IsNullOrWhiteSpace(result.Content));
        }

        #endregion
    }
}