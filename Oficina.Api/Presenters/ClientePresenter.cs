using Oficina.Api.DTO.Cliente;
using Oficina.Application.UseCases.Clientes.Dtos;

namespace Oficina.Api.Presenters;

/// <summary>
/// Converte a saída dos casos de uso de cliente no formato exposto pela API.
/// </summary>
public static class ClientePresenter
{
    public static ClienteResponse ParaResponse(ClienteOutput output) => new()
    {
        IdCliente = output.IdCliente,
        Nome = output.Nome,
        Documento = output.Documento,
        TipoDocumento = output.TipoDocumento,
        Email = output.Email,
        Telefone = output.Telefone
    };
}
