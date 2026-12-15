using Oficina.Domain.Entities;

namespace Oficina.Application.UseCases.Servicos.Dtos;
/// <summary>
/// Dados de saída dos casos de uso de um serviço. Não expõe a entidade diretamente.
/// </summary>
public sealed record ServicoOutput
(
    int IdServico,
    string Nome,
    string Descricao,
    decimal ValorEstipulado,
    bool Ativo
)
{
    public static ServicoOutput De(Servico servico) =>
        new ServicoOutput(
            servico.IdServico,
            servico.Nome,
            servico.Descricao,
            servico.ValorEstipulado,
            servico.Ativo
        );
}
