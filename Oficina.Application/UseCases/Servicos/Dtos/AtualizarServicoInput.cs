namespace Oficina.Application.UseCases.Servicos.Dtos;
/// <summary>
/// Atualizar um serviço existente.
/// </summary>
/// <param name="IdServico"></param>
/// <param name="Nome"></param>
/// <param name="Descricao"></param>
/// <param name="ValorEstipulado"></param>
/// <param name="Ativo"></param>
public sealed record AtualizarServicoInput(
    int IdServico,
    string Nome,
    string Descricao,
    decimal ValorEstipulado,
    bool Ativo
);
