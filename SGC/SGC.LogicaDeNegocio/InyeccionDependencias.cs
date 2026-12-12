using Microsoft.Extensions.DependencyInjection;
using SGC.Abstracciones.Interfaces;
using SGC.LogicaDeNegocio.Servicios;

namespace SGC.LogicaDeNegocio;

public static class InyeccionDependencias
{
    public static IServiceCollection AddLogicaDeNegocio(this IServiceCollection services)
    {
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IBitacoraService, BitacoraService>();
        services.AddScoped<IInicializadorService, InicializadorService>();

        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<ISolicitudCreditoService, SolicitudCreditoService>();
        services.AddScoped<ISeguimientoService, SeguimientoService>();
        services.AddScoped<IEquipoService, EquipoService>();
        services.AddScoped<IInventarioService, InventarioService>();
        services.AddScoped<IComercialService, ComercialService>();
        services.AddScoped<IServicioTecnicoService, ServicioTecnicoService>();

        services.AddScoped<IModeloEquipoService, ModeloEquipoService>();
        return services;
    }
}
