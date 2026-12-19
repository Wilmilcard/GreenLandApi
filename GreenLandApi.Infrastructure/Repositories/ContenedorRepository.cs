using GreenLandApi.Domain.Entities;
using GreenLandApi.Domain.Interfaces.Repositories;
using GreenLandApi.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLandApi.Infrastructure.Repositories
{
    public class ContenedorRepository : IContenedorRepository
    {
        private readonly GreenLandDbContext _context;

        private readonly ResiliencePipeline _pipeline;

        public ContenedorRepository(GreenLandDbContext context, ResiliencePipeline pipeline)
        {
            _context = context;
            _pipeline = pipeline;
        }

        public async Task<IEnumerable<Contenedor>> GetAllAsync()
        {
            return await _pipeline.ExecuteAsync(
                async cancellationToken => await _context.Contenedores.AsNoTracking().ToListAsync(cancellationToken)
            );
        }

        public async Task<Contenedor?> GetByIdAsync(int id)
        {
            return await _pipeline.ExecuteAsync(
                async cancellationToken => await _context.Contenedores.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id,cancellationToken)
            );
        }

        public async Task<Contenedor> CreateAsync(Contenedor contenedor)
        {
            return await _pipeline.ExecuteAsync(
                async cancellationToken =>
                {
                    await _context.Contenedores.AddAsync(
                        contenedor,
                        cancellationToken
                    );

                    await _context.SaveChangesAsync(cancellationToken);

                    return contenedor;
                }
            );
        }

        public async Task UpdateAsync(Contenedor contenedor)
        {
            await _pipeline.ExecuteAsync(
                async cancellationToken =>
                {
                    _context.Contenedores.Update(contenedor);

                    await _context.SaveChangesAsync(cancellationToken);
                }
            );
        }

        public async Task DeleteAsync(int id)
        {
            await _pipeline.ExecuteAsync(
                async cancellationToken =>
                {
                    var contenedor = await _context.Contenedores.FirstOrDefaultAsync(c => c.Id == id,cancellationToken);

                    if (contenedor is not null)
                    {
                        _context.Contenedores.Remove(contenedor);

                        await _context.SaveChangesAsync(cancellationToken);
                    }
                }
            );
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _pipeline.ExecuteAsync(
                async cancellationToken => await _context.Contenedores.AnyAsync(c => c.Id == id,cancellationToken)
            );
        }
    }
}
