using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.FacturacionElectronica;
using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL
{
    public partial class ASCOBRADbContext : DbContext
    {
        public DbSet<FEGOSVData> FEGOSVData { get; set; }
        public DbSet<EmisorConfig> EmisorConfig { get; set; }
        public DbSet<IdentificacionConfig> IdentificacionConfig { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<TipoItem> TipoItems { get; set; }
        public DbSet<UnidadMedida> UnidadMedidas { get; set; }
        public DbSet<SujetoExcluido> SujetoExcluidos { get; set; }
        public DbSet<TipoDocumentos> TipoDocumentos { get; set; }
        public DbSet<CodActividad> CodActividad { get; set; }
        public DbSet<FEGOSVDataInvalidacion> FEGOSVDataInvalidacion { get; set; }
        public DbSet<FEGOSVDataContigencia> FEGOSVDataContigencia { get; set; }
        private void OnModelCreatingFacturacionElectronica(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FEGOSVData>().ToTable("fegosv");
            modelBuilder.Entity<FEGOSVData>().HasKey(s => s.Id);

            // Configuración de Producto
            modelBuilder.Entity<Producto>()
                .ToTable("productos")
                .HasOne(p => p.TipoItem)
                .WithMany()
                .HasForeignKey(p => p.IdTipoItem)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.UniMedida)
                .WithMany()
                .HasForeignKey(p => p.IdUniMedida)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuración de TipoItem
            modelBuilder.Entity<TipoItem>()
                .ToTable("tipoitems");

            // Configuración de UnidadMedida
            modelBuilder.Entity<UnidadMedida>()
                .ToTable("unidadmedidas");
            modelBuilder.Entity<FEGOSVData>().ToTable("fegosv");
            modelBuilder.Entity<FEGOSVData>().HasKey(s => s.Id);


            // Relación entre SujetoExcluido y TipoDocumento (clave foránea)
            modelBuilder.Entity<SujetoExcluido>()
                .HasOne(s => s.TipoDocumento)
                .WithMany()  // Si TipoDocumento tiene muchos SujetoExcluidos, usa .WithMany()
                .HasForeignKey(s => s.IdTipoDocumento);  // Clave foránea en SujetoExcluido

            // Relación entre SujetoExcluido y CodActividad (clave foránea)
            modelBuilder.Entity<SujetoExcluido>()
                .HasOne(s => s.CodActividad)
                .WithMany()  // Si CodActividad tiene muchos SujetoExcluidos, usa .WithMany()
                .HasForeignKey(s => s.IdCodActividad);  // Clave foránea en SujetoExcluido

            modelBuilder.Entity<FEGOSVDataInvalidacion>()
               .ToTable("fegosvinvalidacion")
               .HasOne(p => p.FEGOSVData)
               .WithMany(g => g.FEGOSVDataInvalidaciones)
               .HasForeignKey(p => p.IdFEGOSV)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FEGOSVDataContigencia>().ToTable("fegosvcontigencia");
            modelBuilder.Entity<FEGOSVDataContigencia>().HasKey(s => s.Id);
        }
    }
}
