using Moq;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.UseCases.Autenticacao;
using Oficina.Application.UseCases.Autenticacao.Dtos;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.Models;
using System.Security.Claims;

namespace Oficina.Tests.Application.UseCases.Autenticacao;

/// <summary>
/// Regra de quem pode logar e quais claims recebe. A assinatura do JWT em si (ITokenGenerator)
/// é simulada e testada à parte em <see cref="Infraestructure.Resources.TokenGeneratorTests"/>.
/// </summary>
public class AutenticarUsuarioUseCaseTests
{
    private const string TokenGerado = "jwt-de-teste";
    private const string SenhaCorreta = "senha123";

    private readonly Mock<IUsuarioRepository> _usuarioRepositoryMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly Mock<ITokenGenerator> _tokenGeneratorMock = new();
    private readonly AutenticarUsuarioUseCase _sut;

    public AutenticarUsuarioUseCaseTests()
    {
        _tokenGeneratorMock.Setup(t => t.GerarTokenAcesso(It.IsAny<IEnumerable<Claim>>())).Returns(TokenGerado);
        _sut = new AutenticarUsuarioUseCase(_usuarioRepositoryMock.Object, _passwordHasherMock.Object, _tokenGeneratorMock.Object);
    }

    private static UsuarioAutenticacao CriarUsuario(bool ativo = true, bool? colaboradorAtivo = true, int? idColaborador = 10) => new()
    {
        IdUsuario = 1,
        Login = "usuario@teste.com",
        Senha = "hash-da-senha",
        UsuarioAtivo = ativo,
        IdColaborador = idColaborador,
        Cpf = "12345678900",
        Email = "usuario@empresa.com",
        IdDepartamento = 2,
        ColaboradorAtivo = colaboradorAtivo
    };

    private void ConfigurarUsuario(UsuarioAutenticacao usuario, bool senhaConfere = true)
    {
        _usuarioRepositoryMock.Setup(r => r.ObterPorLoginAsync(usuario.Login, It.IsAny<CancellationToken>())).ReturnsAsync(usuario);
        _passwordHasherMock.Setup(h => h.Verificar(SenhaCorreta, usuario.Senha)).Returns(senhaConfere);
    }

    [Fact]
    public async Task ExecutarAsync_CredenciaisValidas_DeveRetornarOTokenGerado()
    {
        var usuario = CriarUsuario();
        ConfigurarUsuario(usuario);

        var resultado = await _sut.ExecutarAsync(new AutenticarUsuarioInput(usuario.Login, SenhaCorreta));

        Assert.Equal(TokenGerado, resultado);
    }

    [Fact]
    public async Task ExecutarAsync_DeveGerarAsClaimsDoUsuarioEDoColaborador()
    {
        var usuario = CriarUsuario();
        ConfigurarUsuario(usuario);

        await _sut.ExecutarAsync(new AutenticarUsuarioInput(usuario.Login, SenhaCorreta));

        _tokenGeneratorMock.Verify(t => t.GerarTokenAcesso(It.Is<IEnumerable<Claim>>(claims =>
            claims.Any(c => c.Type == ClaimTypes.NameIdentifier && c.Value == "1") &&
            claims.Any(c => c.Type == "unique_name" && c.Value == usuario.Login) &&
            claims.Any(c => c.Type == "jti") &&
            claims.Any(c => c.Type == "id_colaborador" && c.Value == "10") &&
            claims.Any(c => c.Type == "cpf" && c.Value == "12345678900") &&
            claims.Any(c => c.Type == ClaimTypes.Email && c.Value == "usuario@empresa.com") &&
            claims.Any(c => c.Type == "id_departamento" && c.Value == "2"))),
            Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_UsuarioNaoEncontrado_DeveRetornarNullSemGerarToken()
    {
        _usuarioRepositoryMock
            .Setup(r => r.ObterPorLoginAsync("ninguem@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((UsuarioAutenticacao?)null);

        var resultado = await _sut.ExecutarAsync(new AutenticarUsuarioInput("ninguem@teste.com", SenhaCorreta));

        Assert.Null(resultado);
        _tokenGeneratorMock.Verify(t => t.GerarTokenAcesso(It.IsAny<IEnumerable<Claim>>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_UsuarioInativo_DeveRetornarNull()
    {
        var usuario = CriarUsuario(ativo: false);
        ConfigurarUsuario(usuario);

        Assert.Null(await _sut.ExecutarAsync(new AutenticarUsuarioInput(usuario.Login, SenhaCorreta)));
    }

    [Fact]
    public async Task ExecutarAsync_SenhaIncorreta_DeveRetornarNull()
    {
        var usuario = CriarUsuario();
        ConfigurarUsuario(usuario, senhaConfere: false);

        Assert.Null(await _sut.ExecutarAsync(new AutenticarUsuarioInput(usuario.Login, "senha-errada")));
    }

    [Fact]
    public async Task ExecutarAsync_ColaboradorInativo_DeveRetornarNull()
    {
        var usuario = CriarUsuario(colaboradorAtivo: false);
        ConfigurarUsuario(usuario);

        Assert.Null(await _sut.ExecutarAsync(new AutenticarUsuarioInput(usuario.Login, SenhaCorreta)));
    }

    [Fact]
    public async Task ExecutarAsync_ColaboradorComStatusNulo_DeveRetornarNull()
    {
        var usuario = CriarUsuario(colaboradorAtivo: null);
        ConfigurarUsuario(usuario);

        Assert.Null(await _sut.ExecutarAsync(new AutenticarUsuarioInput(usuario.Login, SenhaCorreta)));
    }

    [Fact]
    public async Task ExecutarAsync_SemColaboradorVinculado_DeveRetornarToken()
    {
        var usuario = CriarUsuario(idColaborador: null, colaboradorAtivo: false);
        ConfigurarUsuario(usuario);

        Assert.Equal(TokenGerado, await _sut.ExecutarAsync(new AutenticarUsuarioInput(usuario.Login, SenhaCorreta)));
    }
}
