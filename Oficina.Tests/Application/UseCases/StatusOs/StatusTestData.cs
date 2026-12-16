using System.Runtime.CompilerServices;
using Oficina.Domain.Entities;

namespace Oficina.Application.Tests.UseCases.StatusOs;

internal static class StatusTestData
{
    // Monta a entidade por reflexão, sem depender do construtor de Status.
    public static Status CriarEntidade(int id = 1, string nome = "Recebida")
    {
        var status = (Status)RuntimeHelpers.GetUninitializedObject(typeof(Status));
        typeof(Status).GetProperty(nameof(Status.IdStatus))!.SetValue(status, id);
        typeof(Status).GetProperty(nameof(Status.Nome))!.SetValue(status, nome);
        return status;
    }
}
