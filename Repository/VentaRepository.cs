using FinalProgramacion22.Data;
using FinalProgramacion22.Models;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace FinalProgramacion22.Repository
{
    public class VentaRepository : GenericRepository<Venta>
    {
        public void RegistrarVenta(int clienteId, int vehiculoId)
        {
           var vehiculo = _context.Vehiculos.Find(vehiculoId);
            if (vehiculo == null)
            {
                Console.WriteLine("El vehículo no existe.");
                return;
            }
            if (!vehiculo.Disponible)
            {
                Console.WriteLine("El vehículo no está disponible para la venta.");
                return;
            }

            bool yaFueVendido = _context.Ventas.Any(v => v.VehiculoId == vehiculoId.ToString());

            if (yaFueVendido)
            {
                Console.WriteLine("El vehículo ya ha sido vendido.");
                return;
            }
            Venta venta = new Venta
            {
                ClienteId = clienteId.ToString(),
                VehiculoId = vehiculoId.ToString(),
                FechaHora = DateTime.Now
            };

            _context.Ventas.Add(venta);

            vehiculo.Disponible = false;

            _context.SaveChanges();

            Console.WriteLine("Venta registrada correctamente.");
        }
         public List<Venta> ListarVentasDelDia()
         {
            DateTime fechaActual = DateTime.Today;

            return _context.Set<Venta>()
                .Include(v => v.Cliente)
                .Include(v => v.Vehiculo)
                .Where(v => v.FechaHora.Date == fechaActual)
                .ToList();
         }

         public void ReporteVentasPorTipo()
         {
             var reporte = _context.Ventas
                 .Include(v => v.Vehiculo)
                 .GroupBy(v => v.Vehiculo.Tipo);

             foreach (var grupo in reporte)
             {
                foreach (var venta in grupo)
                {
                    Console.WriteLine("Tipo: " + venta.Vehiculo.Tipo);
                    break;
                }
                
                Console.WriteLine("Cantidad de ventas: " + grupo.Count());
             }
         }

    }
}