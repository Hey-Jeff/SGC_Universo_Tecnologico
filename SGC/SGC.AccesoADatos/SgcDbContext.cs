using Microsoft.EntityFrameworkCore;
using SGC.Abstracciones.Entidades;
using NombresRol = SGC.Abstracciones.Constantes.Roles;

namespace SGC.AccesoADatos;

public class SgcDbContext : DbContext
{
    public SgcDbContext(DbContextOptions<SgcDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<UsuarioRol> UsuarioRoles => Set<UsuarioRol>();
    public DbSet<BitacoraEvento> Bitacora => Set<BitacoraEvento>();

    //daniel
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<SolicitudCredito> SolicitudesCredito => Set<SolicitudCredito>();
    public DbSet<DocumentoSolicitudCredito> DocumentosSolicitudCredito => Set<DocumentoSolicitudCredito>();

    public DbSet<MovimientoCredito> MovimientosCredito => Set<MovimientoCredito>();
    public DbSet<DocumentoCredito> DocumentosCredito => Set<DocumentoCredito>();

    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<ModeloEquipo> ModelosEquipo => Set<ModeloEquipo>();
    public DbSet<LecturaMensual> LecturasMensuales => Set<LecturaMensual>();
    public DbSet<Articulo> Articulos => Set<Articulo>();
    public DbSet<CompatibilidadRepuesto> CompatibilidadesRepuesto => Set<CompatibilidadRepuesto>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
    public DbSet<Cotizacion> Cotizaciones => Set<Cotizacion>();
    public DbSet<DetalleCotizacion> DetallesCotizacion => Set<DetalleCotizacion>();
    public DbSet<OperacionComercial> OperacionesComerciales => Set<OperacionComercial>();
    public DbSet<SolicitudServicio> SolicitudesServicio => Set<SolicitudServicio>();
    public DbSet<OrdenTrabajo> OrdenesTrabajo => Set<OrdenTrabajo>();
    public DbSet<DetalleOrdenRepuesto> DetallesOrdenRepuesto => Set<DetalleOrdenRepuesto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rol>(e =>
        {
            e.ToTable("Roles");
            e.HasKey(r => r.Id);
            e.Property(r => r.Nombre).IsRequired().HasMaxLength(50);
            e.Property(r => r.Descripcion).IsRequired().HasMaxLength(100);
            e.HasIndex(r => r.Nombre).IsUnique();

            e.HasData(
                new Rol { Id = 1, Nombre = NombresRol.Administrador, Descripcion = "Administrador / Propietario" },
                new Rol { Id = 2, Nombre = NombresRol.ServicioCliente, Descripcion = "Servicio al cliente" },
                new Rol { Id = 3, Nombre = NombresRol.Analista, Descripcion = "Analista" },
                new Rol { Id = 4, Nombre = NombresRol.Gestor, Descripcion = "Gestor / Operativo" });
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.HasKey(u => u.Id);
            e.Property(u => u.Nombre).IsRequired().HasMaxLength(100);
            e.Property(u => u.Correo).IsRequired().HasMaxLength(150);
            e.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
            e.HasIndex(u => u.Correo).IsUnique();
        });

        modelBuilder.Entity<UsuarioRol>(e =>
        {
            e.ToTable("UsuarioRoles");
            e.HasKey(ur => new { ur.UsuarioId, ur.RolId });

            e.HasOne(ur => ur.Usuario)
                .WithMany(u => u.UsuarioRoles)
                .HasForeignKey(ur => ur.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(ur => ur.Rol)
                .WithMany(r => r.UsuarioRoles)
                .HasForeignKey(ur => ur.RolId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BitacoraEvento>(e =>
        {
            e.ToTable("BitacoraEventos");
            e.HasKey(b => b.Id);
            e.Property(b => b.Entidad).IsRequired().HasMaxLength(60);
            e.Property(b => b.Registro).IsRequired().HasMaxLength(100);
            e.Property(b => b.Accion).IsRequired().HasMaxLength(60);
            e.Property(b => b.Detalle).HasMaxLength(500);
            e.HasIndex(b => b.Fecha);

            e.HasOne(b => b.Usuario)
                .WithMany()
                .HasForeignKey(b => b.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("Clientes");
            e.HasKey(c => c.Id);
            e.Property(c => c.Identificacion).IsRequired().HasMaxLength(30);
            e.Property(c => c.NombreCompleto).IsRequired().HasMaxLength(150);
            e.Property(c => c.Correo).IsRequired().HasMaxLength(150);
            e.Property(c => c.Telefono).IsRequired().HasMaxLength(25);
            e.Property(c => c.Direccion).IsRequired().HasMaxLength(250);
            e.HasIndex(c => c.Identificacion).IsUnique();
        });

        modelBuilder.Entity<SolicitudCredito>(e =>
        {
            e.ToTable("SolicitudesCredito");
            e.HasKey(s => s.Id);
            e.Property(s => s.Monto).HasPrecision(18, 2).IsRequired();
            e.Property(s => s.Comentarios).HasMaxLength(1000);
            e.Property(s => s.Estado).IsRequired().HasMaxLength(30);
            e.HasIndex(s => new { s.ClienteId, s.Estado });
            e.Property(s => s.Version).HasColumnType("rowversion").IsRowVersion().IsRequired();
            e.HasOne(s => s.Cliente).WithMany().HasForeignKey(s => s.ClienteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Usuario>().WithMany().HasForeignKey(s => s.UsuarioRegistroId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovimientoCredito>(e =>
        {
            e.ToTable("MovimientosCredito");
            e.HasKey(m => m.Id);
            e.Property(m => m.Accion).IsRequired().HasMaxLength(60);
            e.Property(m => m.EstadoAnterior).HasMaxLength(30);
            e.Property(m => m.EstadoNuevo).IsRequired().HasMaxLength(30);
            e.Property(m => m.Comentario).IsRequired().HasMaxLength(500);
            e.HasOne(m => m.Solicitud).WithMany(s => s.Movimientos)
                .HasForeignKey(m => m.SolicitudCreditoId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.Usuario).WithMany()
                .HasForeignKey(m => m.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DocumentoCredito>(e =>
        {
            e.ToTable("DocumentosCredito");
            e.HasKey(d => d.Id);
            e.Property(d => d.Nombre).IsRequired().HasMaxLength(255);
            e.Property(d => d.Contenido).IsRequired();
            e.HasOne(d => d.Solicitud).WithMany(s => s.DocumentosAdjuntos)
                .HasForeignKey(d => d.SolicitudCreditoId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<Usuario>().WithMany().HasForeignKey(d => d.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DocumentoSolicitudCredito>(e =>
        {
            e.ToTable("DocumentosSolicitudCredito");
            e.HasKey(d => d.Id);
            e.Property(d => d.NombreOriginal).IsRequired().HasMaxLength(255);
            e.Property(d => d.NombreAlmacenado).IsRequired().HasMaxLength(100);
            e.Property(d => d.RutaRelativa).IsRequired().HasMaxLength(500);
            e.HasOne(d => d.Solicitud).WithMany(s => s.Documentos)
                .HasForeignKey(d => d.SolicitudCreditoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ModeloEquipo>(e =>
        {
            e.ToTable("ModelosEquipo");
            e.HasKey(x => x.Id);
            e.Property(x => x.Marca).IsRequired().HasMaxLength(80);
            e.Property(x => x.Modelo).IsRequired().HasMaxLength(120);
            e.HasIndex(x => new { x.Marca, x.Modelo }).IsUnique();
        });

        modelBuilder.Entity<Equipo>(e =>
        {
            e.ToTable("Equipos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Serie).HasMaxLength(60);
            e.Property(x => x.Ubicacion).IsRequired().HasMaxLength(120);
            e.Property(x => x.Estado).IsRequired().HasMaxLength(30);
            e.HasIndex(x => x.Serie).IsUnique().HasFilter("[Serie] IS NOT NULL");
            e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ModeloEquipo).WithMany(x => x.Equipos).HasForeignKey(x => x.ModeloEquipoId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LecturaMensual>(e =>
        {
            e.ToTable("LecturasMensuales");
            e.HasKey(x => x.Id);
            e.Property(x => x.Periodo).IsRequired().HasMaxLength(7);
            e.HasIndex(x => new { x.EquipoId, x.Periodo }).IsUnique();
            e.HasOne(x => x.Equipo).WithMany(x => x.Lecturas).HasForeignKey(x => x.EquipoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.UsuarioRegistro).WithMany().HasForeignKey(x => x.UsuarioRegistroId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Articulo>(e =>
        {
            e.ToTable("Articulos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Codigo).IsRequired().HasMaxLength(30);
            e.Property(x => x.Descripcion).IsRequired().HasMaxLength(200);
            e.Property(x => x.Tipo).IsRequired().HasMaxLength(30);
            e.Property(x => x.Costo).HasPrecision(18, 2);
            e.Property(x => x.StockActual).IsConcurrencyToken();
            e.HasIndex(x => x.Codigo).IsUnique();
        });

        modelBuilder.Entity<CompatibilidadRepuesto>(e =>
        {
            e.ToTable("CompatibilidadesRepuesto");
            e.HasKey(x => new { x.ArticuloId, x.ModeloEquipoId });
            e.HasOne(x => x.Articulo).WithMany(x => x.Compatibilidades).HasForeignKey(x => x.ArticuloId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.ModeloEquipo).WithMany().HasForeignKey(x => x.ModeloEquipoId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovimientoInventario>(e =>
        {
            e.ToTable("MovimientosInventario");
            e.HasKey(x => x.Id);
            e.Property(x => x.Tipo).IsRequired().HasMaxLength(30);
            e.Property(x => x.Motivo).IsRequired().HasMaxLength(200);
            e.HasIndex(x => x.Fecha);
            e.HasOne(x => x.Articulo).WithMany(x => x.Movimientos).HasForeignKey(x => x.ArticuloId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cotizacion>(e =>
        {
            e.ToTable("Cotizaciones");
            e.HasKey(x => x.Id);
            e.Property(x => x.NombreProspecto).HasMaxLength(150);
            e.Property(x => x.Estado).IsRequired().HasMaxLength(30);
            e.Property(x => x.PorcentajeImpuesto).HasPrecision(5, 2);
            e.Property(x => x.Subtotal).HasPrecision(18, 2);
            e.Property(x => x.Impuesto).HasPrecision(18, 2);
            e.Property(x => x.Total).HasPrecision(18, 2);
            e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DetalleCotizacion>(e =>
        {
            e.ToTable("DetallesCotizacion");
            e.HasKey(x => x.Id);
            e.Property(x => x.PrecioUnitario).HasPrecision(18, 2);
            e.Property(x => x.SubtotalLinea).HasPrecision(18, 2);
            e.HasOne(x => x.Cotizacion).WithMany(x => x.Detalles).HasForeignKey(x => x.CotizacionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Articulo).WithMany().HasForeignKey(x => x.ArticuloId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OperacionComercial>(e =>
        {
            e.ToTable("OperacionesComerciales");
            e.HasKey(x => x.Id);
            e.Property(x => x.TipoOperacion).IsRequired().HasMaxLength(30);
            e.Property(x => x.MontoTotal).HasPrecision(18, 2);
            e.Property(x => x.Observaciones).HasMaxLength(500);
            e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Equipo).WithMany().HasForeignKey(x => x.EquipoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SolicitudServicio>(e =>
        {
            e.ToTable("SolicitudesServicio");
            e.HasKey(x => x.Id);
            e.Property(x => x.DescripcionProblema).IsRequired().HasMaxLength(500);
            e.Property(x => x.Estado).IsRequired().HasMaxLength(30);
            e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Equipo).WithMany().HasForeignKey(x => x.EquipoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.TecnicoAsignado).WithMany().HasForeignKey(x => x.TecnicoAsignadoId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrdenTrabajo>(e =>
        {
            e.ToTable("OrdenesTrabajo");
            e.HasKey(x => x.Id);
            e.Property(x => x.Estado).IsRequired().HasMaxLength(30).IsConcurrencyToken();
            e.HasOne(x => x.SolicitudServicio).WithMany(x => x.Ordenes).HasForeignKey(x => x.SolicitudServicioId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Responsable).WithMany().HasForeignKey(x => x.ResponsableId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DetalleOrdenRepuesto>(e =>
        {
            e.ToTable("DetallesOrdenRepuesto");
            e.HasKey(x => x.Id);
            e.Property(x => x.DescontadoInventario).IsConcurrencyToken();
            e.HasOne(x => x.OrdenTrabajo).WithMany(x => x.RepuestosUtilizados).HasForeignKey(x => x.OrdenTrabajoId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Articulo).WithMany().HasForeignKey(x => x.ArticuloId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
