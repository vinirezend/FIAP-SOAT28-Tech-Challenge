using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.ValueObjects;

namespace Oficina.Application.Tests.UseCases.Colaboradores;

internal static class ColaboradorTestData
{
    public const string CpfValido = "52998224725";
    public const string EmailValido = "carlos@oficina.com";
    public const int IdDepartamentoValido = 2;

    // IdUsuario fica com o valor padrão, para compilar com qualquer que seja o tipo.
    public static Colaborador CriarEntidade(string nome = "Carlos Souza") => Colaborador.Criar(
        nome,
        Documento.Criar(CpfValido),
        Email.Criar(EmailValido),
        (Departamento)IdDepartamentoValido,
        default);
}
