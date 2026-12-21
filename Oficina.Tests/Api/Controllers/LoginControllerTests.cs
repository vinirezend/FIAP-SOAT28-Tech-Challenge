using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Oficina.Api.Controllers;
using Oficina.Api.DTO.Login;
using Oficina.Application.UseCases.Autenticacao.Dtos;
using Oficina.Application.UseCases.Autenticacao.Interfaces;

namespace Oficina.Tests.API.Controllers;

public class LoginControllerTests
{
    private readonly Mock<IAutenticarUsuarioUseCase> _autenticarMock = new();
    private readonly LoginController _controller;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public LoginControllerTests()
    {
        _controller = new LoginController
        {
            // Problem(...) usa o ProblemDetailsFactory do HttpContext; sem ele cai no padrão do MVC
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
    }

    [Fact]
    public async Task SignIn_ComCredenciaisInvalidas_DeveRetornarUnauthorizedComProblemDetails()
    {
        var request = new LoginRequest { Login = "usuario@teste.com", Senha = "senhaIncorreta" };
        _autenticarMock
            .Setup(u => u.ExecutarAsync(It.Is<AutenticarUsuarioInput>(i => i.Login == request.Login && i.Senha == request.Senha), _ct))
            .ReturnsAsync((string?)null);

        var resultado = await _controller.SignIn(request, _autenticarMock.Object, _ct);

        var objectResult = Assert.IsType<ObjectResult>(resultado.Result);
        Assert.Equal(StatusCodes.Status401Unauthorized, objectResult.StatusCode);

        var problema = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal("Login ou senha incorretos.", problema.Detail);
    }

    [Fact]
    public async Task SignIn_ComCredenciaisValidas_DeveRetornarOkComToken()
    {
        var request = new LoginRequest { Login = "usuario@teste.com", Senha = "senha123" };
        const string tokenEsperado = "jwt-de-teste";
        _autenticarMock
            .Setup(u => u.ExecutarAsync(It.Is<AutenticarUsuarioInput>(i => i.Login == request.Login && i.Senha == request.Senha), _ct))
            .ReturnsAsync(tokenEsperado);

        var resultado = await _controller.SignIn(request, _autenticarMock.Object, _ct);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(tokenEsperado, ok.Value);
    }
}
