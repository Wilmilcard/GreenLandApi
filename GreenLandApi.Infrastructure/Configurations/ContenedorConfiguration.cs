using GreenLandApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLandApi.Infrastructure.Configurations
{
    public class ContenedorConfiguration : IEntityTypeConfiguration<Contenedor>
    {
        public void Configure(EntityTypeBuilder<Contenedor> builder)
        {
            builder.ToTable("contenedores", "dbo");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(c => c.Prefijo)
                .HasColumnName("prefijo")
                .HasMaxLength(5)
                .IsUnicode(false);

            builder.Property(c => c.Numero)
                .HasColumnName("numero")
                .HasMaxLength(15)
                .IsUnicode(false);

            builder.Property(c => c.DigitoControl)
                .HasColumnName("digito_control")
                .HasMaxLength(1)
                .IsUnicode(false);

            builder.Property(c => c.IdNaviera)
                .HasColumnName("idnaviera");

            builder.Property(c => c.FechaFabricacion)
                .HasColumnName("fechafabricacion")
                .HasColumnType("date");

            builder.Property(c => c.Tara)
                .HasColumnName("tara")
                .HasPrecision(18, 2);
        }
    }
}
