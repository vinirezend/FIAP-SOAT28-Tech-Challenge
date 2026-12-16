namespace Oficina.Application.UseCases.Servicos.Dtos;
/// <summary>
/// Cadastrar um novo serviço.
/// </summary>
/// <param name="Nome"></param>
/// <param name="Descricao"></param>
/// <param name="ValorEstipulado"></param>
public sealed record CadastrarServicoInput(
    string Nome,
    string Descricao,
    decimal ValorEstipulado
);
