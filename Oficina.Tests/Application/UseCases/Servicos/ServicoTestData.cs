using Oficina.Domain.Entities;

namespace Oficina.Tests.Application.UseCases.Servicos;

/// <summary>
/// Valores válidos e entidades prontas para os testes dos casos de uso de serviço.
/// </summary>
internal static class ServicoTestData
{
    public const string Nome = "Troca de óleo";
    public const string Descricao = "Troca de óleo e filtro";
    public const decimal ValorEstipulado = 150m;
    public const decimal ValorEstipuladoInvalido = 0m;

    public static Servico CriarEntidade(string nome = Nome) =>
        Servico.Criar(nome, Descricao, ValorEstipulado);
}
