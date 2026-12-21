using Oficina.Application.Implementations.Services;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.Interfaces.Services;
using Oficina.Application.UseCases.Acompanhamento;
using Oficina.Application.UseCases.Acompanhamento.Interfaces;
using Oficina.Application.UseCases.Autenticacao;
using Oficina.Application.UseCases.Autenticacao.Interfaces;
using Oficina.Application.UseCases.Clientes;
using Oficina.Application.UseCases.Clientes.Interfaces;
using Oficina.Application.UseCases.Insumos;
using Oficina.Application.UseCases.Insumos.Interfaces;
using Oficina.Application.UseCases.Colaboradores;
using Oficina.Application.UseCases.Colaboradores.Interfaces;
using Oficina.Application.UseCases.Orcamentos;
using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Application.UseCases.OrdensServico;
using Oficina.Application.UseCases.OrdensServico.Interfaces;
using Oficina.Application.UseCases.StatusOS;
using Oficina.Application.UseCases.StatusOS.Interfaces;
using Oficina.Application.UseCases.Veiculos;
using Oficina.Application.UseCases.Veiculos.Interfaces;
using Oficina.Application.UseCases.Servicos;
using Oficina.Application.UseCases.Servicos.Interfaces;
using Oficina.Application.UseCases.Usuarios;
using Oficina.Application.UseCases.Usuarios.Interfaces;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Infrastructure.Configurations;
using Oficina.Infrastructure.Repositories;
using Oficina.Infrastructure.Resources;

namespace Oficina.Api.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services) => services
        .AddScoped<IUsuarioRepository, UsuarioRepository>()
        .AddScoped<IClienteRepository, ClienteRepository>()
        .AddScoped<IVeiculoRepository, VeiculoRepository>()
        .AddScoped<IInsumoRepository, InsumoRepository>()
        .AddScoped<IServicoRepository, ServicoRepository>()
        .AddScoped<IColaboradorRepository, ColaboradorRepository>()
        .AddScoped<IStatusRepository, StatusRepository>()
        .AddScoped<IOrdemServicoRepository, OrdemServicoRepository>();

    public static IServiceCollection AddUseCases(this IServiceCollection services) => services
        .AddScoped<ICadastrarClienteUseCase, CadastrarClienteUseCase>()
        .AddScoped<IAtualizarClienteUseCase, AtualizarClienteUseCase>()
        .AddScoped<IObterClientePorIdUseCase, ObterClientePorIdUseCase>()
        .AddScoped<IObterClientePorDocumentoUseCase, ObterClientePorDocumentoUseCase>()
        .AddScoped<IListarClientesUseCase, ListarClientesUseCase>()
        .AddScoped<IRemoverClienteUseCase, RemoverClienteUseCase>()
        .AddScoped<ICadastrarVeiculoUseCase, CadastrarVeiculoUseCase>()
        .AddScoped<IAtualizarVeiculoUseCase, AtualizarVeiculoUseCase>()
        .AddScoped<IObterVeiculoPorIdUseCase, ObterVeiculoPorIdUseCase>()
        .AddScoped<IObterVeiculoPorPlacaUseCase, ObterVeiculoPorPlacaUseCase>()
        .AddScoped<IListarVeiculosUseCase, ListarVeiculosUseCase>()
        .AddScoped<IRemoverVeiculoUseCase, RemoverVeiculoUseCase>()
        .AddScoped<ICadastrarInsumoUseCase, CadastrarInsumoUseCase>()
        .AddScoped<IAtualizarInsumoUseCase, AtualizarInsumoUseCase>()
        .AddScoped<IObterInsumoPorIdUseCase, ObterInsumoPorIdUseCase>()
        .AddScoped<IListarInsumosUseCase, ListarInsumosUseCase>()
        .AddScoped<IPesquisarInsumosUseCase, PesquisarInsumosUseCase>()
        .AddScoped<IRemoverInsumoUseCase, RemoverInsumoUseCase>()
        .AddScoped<IAdicionarEstoqueInsumoUseCase, AdicionarEstoqueInsumoUseCase>()
        .AddScoped<IRetirarEstoqueInsumoUseCase, RetirarEstoqueInsumoUseCase>()
        .AddScoped<IAdicionarReservaInsumoUseCase, AdicionarReservaInsumoUseCase>()
        .AddScoped<IRetirarReservaInsumoUseCase, RetirarReservaInsumoUseCase>()
        .AddScoped<IMontadorAcompanhamentoOrdemServico, MontadorAcompanhamentoOrdemServico>()
        .AddScoped<IObterAcompanhamentoOrdemServicoUseCase, ObterAcompanhamentoOrdemServicoUseCase>()
        .AddScoped<IEnviarAcompanhamentoOrdemServicoUseCase, EnviarAcompanhamentoOrdemServicoUseCase>()
        .AddScoped<IAtualizarColaboradorUseCase, AtualizarColaboradorUseCase>()
        .AddScoped<ICadastrarColaboradorUseCase, CadastrarColaboradorUseCase>()
        .AddScoped<IListarColaboradoresUseCase, ListarColaboradoresUseCase>()
        .AddScoped<IObterColaboradorPorIdUseCase, ObterColaboradorPorIdUseCase>()
        .AddScoped<IRemoverColaboradorUseCase, RemoverColaboradorUseCase>()
        .AddScoped<ICadastrarServicoUseCase, CadastrarServicoUseCase>()
        .AddScoped<IAtualizarServicoUseCase, AtualizarServicoUseCase>()
        .AddScoped<IObterServicoPorIdUseCase, ObterServicoPorIdUseCase>()
        .AddScoped<IListarServicosUseCase, ListarServicosUseCase>()
        .AddScoped<IPesquisarServicoUseCase, PesquisarServicoUseCase>()
        .AddScoped<IRemoverServicoUseCase, RemoverServicoUseCase>()
        .AddScoped<IListarStatusUseCase, ListarStatusUseCase>()
        .AddScoped<IObterStatusPorIdUseCase, ObterStatusPorIdUseCase>()
        .AddScoped<IColaboradorResponsavelOrcamento, ColaboradorResponsavelOrcamento>()
        .AddScoped<IMontadorOrcamento, MontadorOrcamento>()
        .AddScoped<IObterOrcamentoUseCase, ObterOrcamentoUseCase>()
        .AddScoped<IEnviarOrcamentoUseCase, EnviarOrcamentoUseCase>()
        .AddScoped<IAprovarOrcamentoUseCase, AprovarOrcamentoUseCase>()
        .AddScoped<IRecusarOrcamentoUseCase, RecusarOrcamentoUseCase>()
        .AddScoped<IAutenticarUsuarioUseCase, AutenticarUsuarioUseCase>()
        .AddScoped<IObterUsuarioPorIdUseCase, ObterUsuarioPorIdUseCase>()
        .AddScoped<IObterOrdemServicoPorIdUseCase, ObterOrdemServicoPorIdUseCase>()
        .AddScoped<IListarOrdemServicoUseCase, ListarOrdemServicoUseCase>()
        .AddScoped<IListarOrdemServicoPorVeiculoUseCase, ListarOrdemServicoPorVeiculoUseCase>()
        .AddScoped<IObterHistoricoStatusOrdemServicoUseCase, ObterHistoricoStatusOrdemServicoUseCase>()
        .AddScoped<IObterTempoMedioExecucaoUseCase, ObterTempoMedioExecucaoUseCase>()
        .AddScoped<ICadastrarOrdemServicoUseCase, CadastrarOrdemServicoUseCase>()
        .AddScoped<IAtualizarOrdemServicoUseCase, AtualizarOrdemServicoUseCase>()
        .AddScoped<IAlterarStatusOrdemServicoUseCase, AlterarStatusOrdemServicoUseCase>()
        .AddScoped<IRemoverOrdemServicoUseCase, RemoverOrdemServicoUseCase>()
        .AddScoped<IListarServicosDaOrdemServicoUseCase, ListarServicosDaOrdemServicoUseCase>()
        .AddScoped<IAdicionarServicoNaOrdemServicoUseCase, AdicionarServicoNaOrdemServicoUseCase>()
        .AddScoped<IRemoverServicoDaOrdemServicoUseCase, RemoverServicoDaOrdemServicoUseCase>()
        .AddScoped<IAlterarQuantidadeServicoDaOrdemServicoUseCase, AlterarQuantidadeServicoDaOrdemServicoUseCase>()
        .AddScoped<IListarInsumosDaOrdemServicoUseCase, ListarInsumosDaOrdemServicoUseCase>()
        .AddScoped<IAdicionarInsumoNaOrdemServicoUseCase, AdicionarInsumoNaOrdemServicoUseCase>()
        .AddScoped<IRemoverInsumoDaOrdemServicoUseCase, RemoverInsumoDaOrdemServicoUseCase>()
        .AddScoped<IAlterarQuantidadeInsumoDaOrdemServicoUseCase, AlterarQuantidadeInsumoDaOrdemServicoUseCase>();

    public static IServiceCollection AddApplicationServices(this IServiceCollection services) => services
        .AddScoped<IEnvioLinkAssinadoService, EnvioLinkAssinadoService>();

    public static IServiceCollection AddResources(this IServiceCollection services)
    {
        services.AddOptions<EmailConfiguration>()
            .BindConfiguration(EmailConfiguration.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<LinkAssinadoConfiguration>()
            .BindConfiguration(LinkAssinadoConfiguration.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services
            .AddHttpContextAccessor()
            .AddTransient<ITokenGenerator, TokenGenerator>()
            .AddSingleton<IPasswordHasher, PasswordHasher>()
            .AddScoped<ICurrentUser, CurrentUserService>()
            .AddScoped<IUnitOfWork, UnitOfWork>()
            .AddScoped<IEmailSender, EmailSender>()
            .AddScoped<INotificadorCliente, NotificadorCliente>()
            .AddSingleton(TimeProvider.System)
            .AddSingleton<ILinkAssinadoGenerator, LinkAssinadoGenerator>();
    }
}
