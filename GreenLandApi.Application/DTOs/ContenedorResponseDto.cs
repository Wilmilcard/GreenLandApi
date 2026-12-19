using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLandApi.Application.DTOs
{
    public class ContenedorResponseDto
    {
        public int Id { get; set; }

        public string? Prefijo { get; set; }

        public string? Numero { get; set; }

        public string? DigitoControl { get; set; }

        public int? IdNaviera { get; set; }

        public DateTime? FechaFabricacion { get; set; }

        public decimal? Tara { get; set; }
    }
}
