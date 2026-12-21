namespace Oficina.Application.DTOs;

public sealed record LinkAssinadoOutput
{
    /// <summary>
    /// Link de EnvioLinkAssinadoDTO.Caminho; vazio quando só LinksAssinados é informado.
    /// </summary>
    public string Url { get; init; } = string.Empty;
    public DateTimeOffset ExpiraEm { get; init; }

    /// <summary>
    /// Links gerados a partir de EnvioLinkAssinadoDTO.LinksAssinados (placeholder → URL).
    /// </summary>
    public IReadOnlyDictionary<string, string> Links { get; init; } = new Dictionary<string, string>();
}
