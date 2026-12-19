using GreenLandApi.Domain.Entities;
using GreenLandApi.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLandApi.Infrastructure.Context
{
    public class GreenLandDbContext : DbContext
    {
        public GreenLandDbContext(DbContextOptions<GreenLandDbContext> options) : base(options)
        {
        }

        public DbSet<Contenedor> Contenedores => Set<Contenedor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ContenedorConfiguration());
        }
    }
}
