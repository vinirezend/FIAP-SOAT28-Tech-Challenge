using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.Status;
using Oficina.Application.UseCases.StatusOS.Dtos;
using Oficina.Application.UseCases.StatusOS.Interfaces;

namespace Oficina.Api.Tests.Controllers
{
    public class StatusControllerTests
    {
        private readonly Mock<IListarStatusUseCase> _listarMock = new();
        private readonly Mock<IObterStatusPorIdUseCase> _obterPorIdMock = new();
        private readonly StatusController _sut = new();
        private readonly CancellationToken _ct = new CancellationTokenSource().Token;

        private static void AssertMapeado(StatusOutput output, StatusResponse r)
        {
            Assert.Equal(output.IdStatus, r.IdStatus);
            Assert.Equal(output.Nome, r.Nome);
        }

        #region ObterTodosAsync

        [Fact]
        public async Task ObterTodosAsync_ComStatus_DeveRetornarTodosMapeados()
        {
            var outputs = new List<StatusOutput> { new(1, "Recebida"), new(2, "Em diagnóstico") };
            _listarMock.Setup(u => u.ExecutarAsync(_ct)).ReturnsAsync(outputs);

            var result = await _sut.ObterTodosAsync(_listarMock.Object, _ct);

            var itens = result.Value!.ToList();
            Assert.Equal(2, itens.Count);
            AssertMapeado(outputs[0], itens[0]);
            AssertMapeado(outputs[1], itens[1]);
        }

        [Fact]
        public async Task ObterTodosAsync_SemStatus_DeveRetornarOkVazio()
        {
            _listarMock.Setup(u => u.ExecutarAsync(_ct)).ReturnsAsync(new List<StatusOutput>());

            var result = await _sut.ObterTodosAsync(_listarMock.Object, _ct);

            Assert.Empty(result.Value!);
        }

        #endregion

        #region ObterPorIdAsync

        [Fact]
        public async Task ObterPorIdAsync_Existente_DeveRetornarOk()
        {
            var output = new StatusOutput(1, "Recebida");
            _obterPorIdMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(output);

            var result = await _sut.ObterPorIdAsync(1, _obterPorIdMock.Object, _ct);

            var ok = Assert.IsType<Ok<StatusResponse>>(result.Result);
            AssertMapeado(output, ok.Value!);
        }

        [Fact]
        public async Task ObterPorIdAsync_Inexistente_DeveRetornarNotFound()
        {
            _obterPorIdMock.Setup(u => u.ExecutarAsync(99, _ct)).ReturnsAsync((StatusOutput?)null);

            var result = await _sut.ObterPorIdAsync(99, _obterPorIdMock.Object, _ct);

            var notFound = Assert.IsType<NotFound<string>>(result.Result);
            Assert.Equal("status não encontrado.", notFound.Value);
        }

        #endregion
    }
}
