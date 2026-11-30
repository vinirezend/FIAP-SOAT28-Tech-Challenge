using Oficina.Domain.Entities;
using Oficina.Domain.ValueObjects;

namespace Oficina.Application.Tests.UseCases.Clientes;

/// <summary>
/// Valores válidos e entidades prontas para os testes dos casos de uso de cliente.
/// </summary>
internal static class ClienteTestData
{
    public const string Documento = "32887790056"; // CPF válido
    public const string Email = "lucas.ferreira@example.com";
    public const string Telefone = "1933333333";

    public static Cliente CriarEntidade(string nome = "Lucas Ferreira") =>
        Cliente.Criar(
            nome,
            Domain.ValueObjects.Documento.Criar(Documento),
            Domain.ValueObjects.Email.Criar(Email),
            Domain.ValueObjects.Telefone.Criar(Telefone));
}
