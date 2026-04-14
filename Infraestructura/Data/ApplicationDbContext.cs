using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Data
{
    public class ApplicationDbContext : IdentityDbContext<Usuario>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Negocio> Negocios { get; set; }
        public DbSet<UsuarioNegocio> UsuarioNegocios { get; set; }
        public DbSet<Casa> Casas { get; set; }
        public DbSet<PermisoCasa> PermisoCasas { get; set; }
        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Observacion> Observaciones { get; set; }
        public DbSet<Presupuesto> Presupuestos { get; set; }
        public DbSet<GastoRecurrente> GastosRecurrentes { get; set; }
        public DbSet<Adjunto> Adjuntos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuración de Negocio
            builder.Entity<Negocio>()
                .HasOne(n => n.Creador)
                .WithMany()
                .HasForeignKey(n => n.CreadorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Negocio>()
                .HasMany(n => n.Casas)
                .WithOne(c => c.Negocio)
                .HasForeignKey(c => c.NegocioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de UsuarioNegocio
            builder.Entity<UsuarioNegocio>()
                .HasKey(un => new { un.UsuarioId, un.NegocioId });

            builder.Entity<UsuarioNegocio>()
                .HasOne(un => un.Usuario)
                .WithMany()
                .HasForeignKey(un => un.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UsuarioNegocio>()
                .HasOne(un => un.Negocio)
                .WithMany(n => n.UsuarioNegocios)
                .HasForeignKey(un => un.NegocioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de PermisoCasa
            builder.Entity<PermisoCasa>()
                .HasKey(pc => new { pc.UsuarioId, pc.CasaId });

            builder.Entity<PermisoCasa>()
                .HasOne(pc => pc.Usuario)
                .WithMany()
                .HasForeignKey(pc => pc.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<PermisoCasa>()
                .HasOne(pc => pc.Casa)
                .WithMany(c => c.Permisos)
                .HasForeignKey(pc => pc.CasaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relaciones para Casa
            builder.Entity<Casa>()
                .HasMany(c => c.Gastos)
                .WithOne(g => g.Casa)
                .HasForeignKey(g => g.CasaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Casa>()
                .HasMany(c => c.Observaciones)
                .WithOne(o => o.Casa)
                .HasForeignKey(o => o.CasaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Casa>()
                .HasMany(c => c.Presupuestos)
                .WithOne(p => p.Casa)
                .HasForeignKey(p => p.CasaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Casa>()
                .HasMany(c => c.GastosRecurrentes)
                .WithOne(gr => gr.Casa)
                .HasForeignKey(gr => gr.CasaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relaciones para Adjunto
            builder.Entity<Adjunto>()
                .HasOne(a => a.Gasto)
                .WithMany(g => g.Adjuntos)
                .HasForeignKey(a => a.GastoId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Adjunto>()
                .HasOne(a => a.Observacion)
                .WithMany(o => o.Adjuntos)
                .HasForeignKey(a => a.ObservacionId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}