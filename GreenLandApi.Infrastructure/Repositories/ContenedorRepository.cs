using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GreenLandApi.Domain.Entities;
using GreenLandApi.Domain.Interfaces.Repositories;
using GreenLandApi.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GreenLandApi.Infrastructure.Repositories
{
    public class ContenedorRepository : IContenedorRepository
    {
        private readonly GreenLandDbContext _context;

        public ContenedorRepository(GreenLandDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Contenedor>> GetAllAsync()
        {
            return await _context.Contenedores
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Contenedor?> GetByIdAsync(int id)
        {
            return await _context.Contenedores
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Contenedor> CreateAsync(Contenedor contenedor)
        {
            await _context.Contenedores.AddAsync(contenedor);
            await _context.SaveChangesAsync();

            return contenedor;
        }

        public async Task UpdateAsync(Contenedor contenedor)
        {
            _context.Contenedores.Update(contenedor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var contenedor = await _context.Contenedores
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contenedor is null)
                return;

            _context.Contenedores.Remove(contenedor);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Contenedores.AnyAsync(c => c.Id == id);
        }
    }
}
