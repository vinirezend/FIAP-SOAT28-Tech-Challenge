using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.Usuario;
using Oficina.Application.UseCases.Usuarios.Dtos;
using Oficina.Application.UseCases.Usuarios.Interfaces;

namespace Oficina.Tests.Api.Controllers
{
    public class UsuarioControllerTests
    {
        private readonly Mock<IObterUsuarioPorIdUseCase> _obterUsuarioPorIdMock = new();
        private readonly UsuarioController _sut = new();

        [Fact]
        public async Task ObterAsync_UsuarioExiste_RetornaOkComUsuarioMapeado()
        {
            var token = new CancellationTokenSource().Token;
            _obterUsuarioPorIdMock
                .Setup(u => u.ExecutarAsync(10, token))
                .ReturnsAsync(new UsuarioOutput(10, "joao.silva", true));

            var resultado = await _sut.ObterAsync(10, _obterUsuarioPorIdMock.Object, token);

            var ok = Assert.IsType<Ok<UsuarioResponse>>(resultado.Result);
            Assert.Equal(10, ok.Value!.IdUsuario);
            Assert.Equal("joao.silva", ok.Value.Login);
            Assert.True(ok.Value.Ativo);
            _obterUsuarioPorIdMock.Verify(u => u.ExecutarAsync(10, token), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ObterAsync_UsuarioExiste_PreservaFlagAtivo(bool ativo)
        {
            _obterUsuarioPorIdMock
                .Setup(u => u.ExecutarAsync(5, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UsuarioOutput(5, "maria", ativo));

            var resultado = await _sut.ObterAsync(5, _obterUsuarioPorIdMock.Object, CancellationToken.None);

            var ok = Assert.IsType<Ok<UsuarioResponse>>(resultado.Result);
            Assert.Equal(ativo, ok.Value!.Ativo);
        }

        [Fact]
        public async Task ObterAsync_UsuarioNaoExiste_RetornaNotFound()
        {
            _obterUsuarioPorIdMock
                .Setup(u => u.ExecutarAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((UsuarioOutput?)null);

            var resultado = await _sut.ObterAsync(999, _obterUsuarioPorIdMock.Object, CancellationToken.None);

            Assert.IsType<NotFound>(resultado.Result);
        }

        [Fact]
        public void Controller_PossuiAtributosAuthorizeEApiController()
        {
            var tipo = typeof(UsuarioController);

            Assert.NotNull(tipo.GetCustomAttribute<AuthorizeAttribute>());
            Assert.NotNull(tipo.GetCustomAttribute<ApiControllerAttribute>());
        }
    }
}
