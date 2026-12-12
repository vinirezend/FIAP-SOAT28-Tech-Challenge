namespace Oficina.Application.UseCases.Colaboradores.Dtos;

public sealed record AtualizarColaboradorInput(
    int IdColaborador,
    string Nome,
    string Email,
    int IdDepartamento,
    int? IdUsuario,
    bool Ativo);
