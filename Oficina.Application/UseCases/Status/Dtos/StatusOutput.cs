using Oficina.Domain.Entities;

namespace Oficina.Application.UseCases.StatusOS.Dtos;

public sealed record StatusOutput(int IdStatus, string Nome)
{
    public static StatusOutput De(Status status) => new(status.IdStatus, status.Nome);
}
