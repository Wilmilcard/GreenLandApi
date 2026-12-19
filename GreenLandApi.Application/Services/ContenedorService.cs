using GreenLandApi.Application.DTOs;
using GreenLandApi.Application.Interfaces;
using GreenLandApi.Domain.Entities;
using GreenLandApi.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLandApi.Application.Services
{
    public class ContenedorService : IContenedorService
    {
        private readonly IContenedorRepository _repository;

        public ContenedorService(IContenedorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ContenedorResponseDto>> GetAllAsync()
        {
            var contenedores = await _repository.GetAllAsync();

            return contenedores.Select(MapToResponse);
        }

        public async Task<ContenedorResponseDto?> GetByIdAsync(int id)
        {
            var contenedor = await _repository.GetByIdAsync(id);

            return contenedor is null ? null : MapToResponse(contenedor);
        }

        public async Task<ContenedorResponseDto> CreateAsync(
            ContenedorRequestDto request)
        {
            var contenedor = new Contenedor
            {
                Prefijo = request.Prefijo,
                Numero = request.Numero,
                DigitoControl = request.DigitoControl,
                IdNaviera = request.IdNaviera,
                FechaFabricacion = request.FechaFabricacion,
                Tara = request.Tara
            };

            var created = await _repository.CreateAsync(contenedor);

            return MapToResponse(created);
        }

        public async Task UpdateAsync(
            int id,
            ContenedorRequestDto request)
        {
            var contenedor = await _repository.GetByIdAsync(id);

            if (contenedor is null)
                throw new KeyNotFoundException(
                    $"No existe el contenedor con ID {id}.");

            contenedor.Prefijo = request.Prefijo;
            contenedor.Numero = request.Numero;
            contenedor.DigitoControl = request.DigitoControl;
            contenedor.IdNaviera = request.IdNaviera;
            contenedor.FechaFabricacion = request.FechaFabricacion;
            contenedor.Tara = request.Tara;

            await _repository.UpdateAsync(contenedor);
        }

        public async Task DeleteAsync(int id)
        {
            var exists = await _repository.ExistsAsync(id);

            if (!exists)
                throw new KeyNotFoundException(
                    $"No existe el contenedor con ID {id}.");

            await _repository.DeleteAsync(id);
        }

        private static ContenedorResponseDto MapToResponse(
            Contenedor contenedor)
        {
            return new ContenedorResponseDto
            {
                Id = contenedor.Id,
                Prefijo = contenedor.Prefijo,
                Numero = contenedor.Numero,
                DigitoControl = contenedor.DigitoControl,
                IdNaviera = contenedor.IdNaviera,
                FechaFabricacion = contenedor.FechaFabricacion,
                Tara = contenedor.Tara
            };
        }
    }
}
