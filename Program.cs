using FinalProgramacion22.Models;
using FinalProgramacion22.Repository;

GenericRepository<Vehiculo> vehiculoRepository = new GenericRepository<Vehiculo>();
GenericRepository<Cliente> clienteRepository = new GenericRepository<Cliente>();
VentaRepository ventaRepository = new VentaRepository();

bool Continuar = true;

while (Continuar)

{
    Console.WriteLine(" MENU PRINCIPAL ");
    Console.WriteLine("1. Registrar vehículo");
    Console.WriteLine("2. Registrar cliente");
    Console.WriteLine("3. Registrar venta");
    Console.WriteLine("4. Listar ventas");
    Console.WriteLine("5. Reporte de ventas");
    Console.WriteLine("0. Salir");

    Console.Write("Selecciona la opcion: ");
    string opcion = Console.ReadLine();

    Console.Clear();

    switch (opcion)
    {
        case "1":
            Vehiculos();
            break;

        case "2":
            Clientes();
            break;

        case "3":
            Ventas();
            break;

        case "4":
            ListaVentas();
            break;

        case "5":
            ReporteVenta();
            break;

        case "0":
            Continuar = false;
            Console.WriteLine("Aplicacion finalizado.");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            PresioneParaContinuar();
            break;
    }
}

void Vehiculos()
{
    Console.Write("Marca del vehículo: ");
    string marca = Console.ReadLine();

    while (marca == "")
    {
        Console.WriteLine("La marca no puede estar vacía.");
        Console.Write("Ingrese nuevamente la marca: ");
        marca = Console.ReadLine();
    }

    Console.Write("Modelo del vehículo: ");
    string modelo = Console.ReadLine();

    while (modelo == "")
    {
        Console.WriteLine("El modelo no puede estar vacío.");
        Console.Write("Ingrese nuevamente el modelo: ");
        modelo = Console.ReadLine();
    }

    string tipo = "";

    while(tipo == "")
    {
        Console.WriteLine("Tipos de vehículos:");
        Console.WriteLine("1. Sedán");
        Console.WriteLine("2. SUV");
        Console.WriteLine("3. Pickup");
        Console.WriteLine("4. Hatchback");

        Console.Write("Seleccione el tipo de vehículo: ");
        string opcion = Console.ReadLine();

        Console.Clear();

        switch (opcion)
        {
            case "1":
                tipo = "Sedán";
                break;

            case "2":
                tipo = "SUV";
                break;

            case "3":
                tipo = "Pickup";
                break;

            case "4":
                tipo = "Hatchback";
                break;

            default:
                Console.WriteLine("Tipo inválido. Intente nuevamente.");
                break;
        }

    } 

    Vehiculo vehiculo = new Vehiculo
    {
        Marca = marca,
        Modelo = modelo,
        Tipo = tipo,
        Disponible = true
    };

    vehiculoRepository.Agregar(vehiculo);

    Console.WriteLine("Vehículo agregado correctamente.");

    PresioneParaContinuar();
}

void Clientes()
{
    Console.Write("Nombre del cliente: ");
    string nombre = Console.ReadLine();

    while (nombre == "")
    {
        Console.WriteLine("El nombre no puede estar vacío.");

        Console.Write("Ingrese nuevamente el nombre: ");
        nombre = Console.ReadLine();
    }

    int dni;

    Console.Write("Documento del cliente: ");
    dni = int.Parse(Console.ReadLine());

    while (dni <= 0)
    {
        Console.WriteLine("Documento inválido.");

        Console.Write("Ingrese nuevamente el documento: ");
        dni = int.Parse(Console.ReadLine());
    }

    Console.Write("Correo electrónico del cliente: ");
    string correoElectronico = Console.ReadLine();

    while (correoElectronico == "" ||
           !correoElectronico.Contains("@") ||
           !correoElectronico.Contains("."))
    {
        Console.WriteLine("Correo electrónico inválido.");

        Console.Write("Ingrese nuevamente el correo: ");
        correoElectronico = Console.ReadLine();
    }

    Cliente cliente = new Cliente
    {
        Nombre = nombre,
        Documento = dni,
        CorreoElectronico = correoElectronico
    };

    clienteRepository.Agregar(cliente);

    Console.WriteLine("Cliente agregado correctamente.");

    PresioneParaContinuar();
}

void Ventas()
{
    Console.WriteLine("Clientes disponibles:");

    var clientes = clienteRepository.ObtenerTodos();

    foreach (var cliente in clientes)
    {
        Console.WriteLine($"ID: {cliente.Id} - {cliente.Nombre}");
    }

    Console.Write("Seleccione el ID del cliente: ");
    int clienteId = int.Parse(Console.ReadLine());

    Console.WriteLine("Vehículos disponibles:");

    var vehiculos = vehiculoRepository.ObtenerTodos();

    foreach (var vehiculo in vehiculos)
    {
        if (vehiculo.Disponible == true)
        {
            Console.WriteLine($"ID: {vehiculo.Id}");
            Console.WriteLine($"Marca: {vehiculo.Marca}");
            Console.WriteLine($"Modelo: {vehiculo.Modelo}");
        }
    }

    Console.Write("Seleccione el ID del vehículo: ");
    int vehiculoId = int.Parse(Console.ReadLine());

    Console.Write("Ingrese la fecha de la venta (dd/MM/yyyy): ");
    string fecha = Console.ReadLine();

    Console.Write("Ingrese la hora de la venta (HH:mm): ");
    string hora = Console.ReadLine();

    DateTime fechaHora = DateTime.Parse(fecha + " " + hora);

    ventaRepository.RegistrarVenta(clienteId, vehiculoId, fechaHora);

    PresioneParaContinuar();
}

void ListaVentas()
{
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

        PresioneParaContinuar();
    }

}

void ReporteVenta()
{
    Console.WriteLine("Reporte de ventas por tipo de vehículo:");
    ventaRepository.ReporteVentasPorTipo();
    PresioneParaContinuar();
}

void PresioneParaContinuar()
{
    Console.WriteLine();
    Console.WriteLine("Presione cualquier tecla para continuar...");
    Console.ReadKey();
    Console.Clear();
}





