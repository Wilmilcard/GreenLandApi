using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLandApi.Application.DTOs
{
    public class ContenedorRequestDto
    {
        [MaxLength(5)]
        public string? Prefijo { get; set; }

        [MaxLength(15)]
        public string? Numero { get; set; }

        [MaxLength(1)]
        public string? DigitoControl { get; set; }

        public int? IdNaviera { get; set; }

        public DateTime? FechaFabricacion { get; set; }

        public decimal? Tara { get; set; }
    }
}
