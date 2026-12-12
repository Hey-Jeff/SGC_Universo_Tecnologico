using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SGC.Abstracciones.Interfaces;
using SGC.AccesoADatos.Repositorios;

namespace SGC.AccesoADatos;

public static class InyeccionDependencias
{
    public static IServiceCollection AddAccesoADatos(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<SgcDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        services.AddScoped<IRolRepositorio, RolRepositorio>();
        services.AddScoped<IBitacoraRepositorio, BitacoraRepositorio>();

        services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
        services.AddScoped<ISolicitudCreditoRepositorio, SolicitudCreditoRepositorio>();
        services.AddScoped<ISeguimientoRepositorio, SeguimientoRepositorio>();

        services.AddScoped<IEquipoRepositorio, EquipoRepositorio>();
        services.AddScoped<ILecturaMensualRepositorio, LecturaMensualRepositorio>();
        services.AddScoped<IArticuloRepositorio, ArticuloRepositorio>();
        services.AddScoped<IMovimientoInventarioRepositorio, MovimientoInventarioRepositorio>();
        services.AddScoped<ITransaccionSgc, TransaccionSgc>();
        services.AddScoped<IComercialRepositorio, ComercialRepositorio>();
        services.AddScoped<IServicioTecnicoRepositorio, ServicioTecnicoRepositorio>();

        services.AddScoped<IModeloEquipoRepositorio, ModeloEquipoRepositorio>();
        return services;
    }

    /// 
    /// Crea o actualiza la base de datos. Usa migraciones si el equipo ya las generó;
    /// si no, crea el esquema directamente con EnsureCreated.
    /// 
    public static async Task InicializarBaseDeDatosAsync(this IServiceProvider provider)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SgcDbContext>();

        if (db.Database.GetMigrations().Any())
        {
            await db.Database.MigrateAsync();
        }
        else
        {
            await db.Database.EnsureCreatedAsync();
        }
    }
}
