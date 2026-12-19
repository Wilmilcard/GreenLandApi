using GreenLandApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLandApi.Domain.Interfaces.Repositories
{
    public interface IContenedorRepository
    {
        Task<IEnumerable<Contenedor>> GetAllAsync();

        Task<Contenedor?> GetByIdAsync(int id);

        Task<Contenedor> CreateAsync(Contenedor contenedor);

        Task UpdateAsync(Contenedor contenedor);

        Task DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);
    }
}
