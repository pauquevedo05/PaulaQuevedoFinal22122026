using FinalProgramacion22.Repository;

VentaRepository ventaRepository = new VentaRepository();

var ventas = ventaRepository.ObtenerTodosCon("Cliente");

foreach (var venta in ventas)
{
    string estado;

    if (venta.FechaHora > DateTime.Now)
    {
        estado = "Pendiente";
    }
    else if (venta.FechaHora.Date == DateTime.Today &&
             venta.FechaHora.Hour == DateTime.Now.Hour)
    {
        estado = "En curso";
    }
    else
    {
        estado = "Finalizado";
    }

    Console.WriteLine($"Venta: {venta.Id}");
    Console.WriteLine($"Cliente: {venta.Cliente.Nombre}");
    Console.WriteLine($"Marca: {venta.Vehiculo.Marca}");
    Console.WriteLine($"Modelo: {venta.Vehiculo.Modelo}");
    Console.WriteLine($"Fecha y hora: {venta.FechaHora}");
    Console.WriteLine($"Estado: {estado}");
    Console.WriteLine("--------------------------------");
}

Console.WriteLine("Reporte de ventas por tipo de vehículo:");

ventaRepository.ReporteVentasPorTipo();




