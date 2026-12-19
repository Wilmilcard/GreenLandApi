using GreenLandApi.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLandApi.Application.Interfaces
{
    public interface IContenedorService
    {
        Task<IEnumerable<ContenedorResponseDto>> GetAllAsync();

        Task<ContenedorResponseDto?> GetByIdAsync(int id);

        Task<ContenedorResponseDto> CreateAsync(
            ContenedorRequestDto request);

        Task UpdateAsync(
            int id,
            ContenedorRequestDto request);

        Task DeleteAsync(int id);
    }
}
