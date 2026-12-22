using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProgramacion22.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public string ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public string VehiculoId { get; set; }
        public Vehiculo Vehiculo { get; set; }

        public DateTime FechaHora { get; set; }
    }
}

