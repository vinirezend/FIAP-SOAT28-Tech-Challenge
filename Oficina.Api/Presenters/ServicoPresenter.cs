using Oficina.Application.UseCases.Servicos.Dtos;
using Oficina.Api.DTO.Servico;

namespace Oficina.Api.Presenters;

/// <summary>
/// Converte a saída dos casos de uso de serviço no formato exposto pela API.
/// </summary>
public static class ServicoPresenter
{
    public static ServicoResponse ParaResponse(ServicoOutput output) => new()
    {
        IdServico = output.IdServico,
        Nome = output.Nome,
        Descricao = output.Descricao,
        ValorEstipulado = output.ValorEstipulado,
        Ativo = output.Ativo
    };
}
