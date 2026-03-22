using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using pruebatecnica.Models;

namespace pruebatecnica.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Espacio> Espacios { get; set; }

    public virtual DbSet<Estadosdereserva> Estadosdereservas { get; set; }

    public virtual DbSet<Notifiacione> Notifiaciones { get; set; }

    public virtual DbSet<Reserva> Reservas { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Tiposdeespacio> Tiposdeespacios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Espacio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__espacios__3213E83FA2BE839B");

            entity.ToTable("espacios", "PruebaTecnica");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HoraFinal)
                .HasColumnType("time")
                .HasColumnName("hora_final");
            entity.Property(e => e.HoraInicial)
                .HasColumnType("time")
                .HasColumnName("hora_inicial");
            entity.Property(e => e.IdTipo).HasColumnName("id_tipo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.Ubicacion)
                .HasMaxLength(50)
                .HasColumnName("ubicacion");
            entity.Property(e => e.UrlImagen)
                .HasMaxLength(255)
                .HasColumnName("url_image");
            entity.Property(e => e.Capacidad).HasColumnName("capacidad");
            entity.Property(e => e.Equipamento)
                .HasMaxLength(255)
                .HasColumnName("equipamento");
            entity.Property(e => e.EstadoEspacio).HasColumnName("id_estado");

            entity.HasOne(d => d.IdTipoNavigation).WithMany(p => p.Espacios)
                .HasForeignKey(d => d.IdTipo)
                .HasConstraintName("FK__espacios__id_tip__68D28DBC");

            entity.HasOne(d => d.EstadoEspacioNavigation).WithMany(p => p.Espacios)
                .HasForeignKey(d => d.EstadoEspacio)
                .HasConstraintName("FK__espacios__id_est__7073AF84");
        });

        modelBuilder.Entity<Estadosdereserva>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__estadosd__3213E83F2AC9B2BB");

            entity.ToTable("estadosdereserva", "PruebaTecnica");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Notifiacione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__notifiac__3213E83F79FF2786");

            entity.ToTable("notifiaciones", "PruebaTecnica");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdReserva).HasColumnName("id_reserva");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");

            entity.HasOne(d => d.IdReservaNavigation).WithMany(p => p.Notifiaciones)
                .HasForeignKey(d => d.IdReserva)
                .HasConstraintName("FK__notifiaci__id_re__640DD89F");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Notifiaciones)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK__notifiaci__id_us__6319B466");
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__reservas__3213E83F721DCE27");

            entity.ToTable("reservas", "PruebaTecnica");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Fecha)
                .HasColumnType("date")
                .HasColumnName("fecha");
            entity.Property(e => e.HoraFin)
                .HasColumnType("time")
                .HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio)
                .HasColumnType("time")
                .HasColumnName("hora_inicio");
            entity.Property(e => e.IdEspacio).HasColumnName("id_espacio");
            entity.Property(e => e.IdEstado).HasColumnName("id_estado")
                .HasDefaultValue(3);
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");

            entity.HasOne(d => d.IdEspacioNavigation).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.IdEspacio)
                .HasConstraintName("FK__reservas__id_esp__65F62111");

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.IdEstado)
                .HasConstraintName("FK__reservas__id_est__67DE6983");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK__reservas__id_usu__6501FCD8");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__roles__3213E83FC2D095FD");

            entity.ToTable("roles", "PruebaTecnica");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tiposdeespacio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tiposdee__3213E83F32C1C084");

            entity.ToTable("tiposdeespacios", "PruebaTecnica");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__usuarios__3213E83FF5AD87EE");

            entity.ToTable("usuarios", "PruebaTecnica");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Contraseña)
                .HasMaxLength(255)
                .HasColumnName("contraseña");
            entity.Property(e => e.Correo)
                .HasMaxLength(255)
                .HasColumnName("correo");
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("FK__usuarios__id_rol__6225902D");
        });

        modelBuilder.Entity<Estadodeespacio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__estadosd__3213E83F36F97C64");
            entity.ToTable("estadosdeespacio", "PruebaTecnica");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
