using Oficina.Application.DTOs;

namespace Oficina.Application.Interfaces.Services
{
    public interface IEnvioLinkAssinadoService
    {
        Task<LinkAssinadoOutput> EnviarAsync(EnvioLinkAssinadoDTO envio, CancellationToken cancellationToken = default);
    }
}
