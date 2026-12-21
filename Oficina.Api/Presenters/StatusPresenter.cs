using Oficina.Api.DTO.Status;
using Oficina.Application.UseCases.StatusOS.Dtos;

namespace Oficina.Api.Presenters;

public static class StatusPresenter
{
    public static StatusResponse ParaResponse(StatusOutput output) => new()
    {
        IdStatus = output.IdStatus,
        Nome = output.Nome
    };
}
