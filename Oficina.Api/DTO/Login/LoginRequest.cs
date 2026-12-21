using System.ComponentModel.DataAnnotations;

namespace Oficina.Api.DTO.Login;

public sealed record LoginRequest
{
    [Required] public string Login { get; init; } = string.Empty;
    [Required] public string Senha { get; init; } = string.Empty;
}
