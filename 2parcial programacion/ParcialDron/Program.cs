using Microsoft.Extensions.Configuration;
using ParcialDron;

Console.WriteLine("===============================================");
Console.WriteLine(" SIMULADOR DE TRAYECTORIA DE DRON AUTOMATIZADO ");
Console.WriteLine("===============================================");

IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

string? connectionString = config.GetConnectionString("PostgresConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Error: no se encontró la cadena de conexión.");
    return;
}

int n = LeerEnteroMayorOIgual("Ingrese el tamaño del terreno N: ", 1);

int xInicio = LeerCoordenada("Ingrese coordenada X inicial: ", n);
int yInicio = LeerCoordenada("Ingrese coordenada Y inicial: ", n);

DronSolver solver = new DronSolver(n);

bool solucion = solver.Resolver(xInicio, yInicio);

if (!solucion)
{
    Console.WriteLine();
    Console.WriteLine("SIN SOLUCIÓN: el dron alcanza parcelas, pero no existe un recorrido válido sin repetir.");
    return;
}

solver.MostrarMatriz();

Console.WriteLine();
Console.WriteLine($"ÉXITO: el dron cubrió {solver.ObtenerTotalAlcanzables()} parcelas alcanzables.");

try
{
    DronRepository repo = new DronRepository(connectionString);

    int idGenerado = repo.GuardarSimulacion(n, xInicio, yInicio, solver.Movimientos);

    Console.WriteLine();
    Console.WriteLine("Simulación guardada correctamente.");
    Console.WriteLine($"ID generado: {idGenerado}");

    repo.MostrarUltimosCinco(idGenerado);
}
catch (Exception ex)
{
    Console.WriteLine();
    Console.WriteLine("Error al guardar en PostgreSQL:");
    Console.WriteLine(ex.Message);
}

static int LeerEnteroMayorOIgual(string mensaje, int minimo)
{
    int valor;

    while (true)
    {
        Console.Write(mensaje);
        string? entrada = Console.ReadLine();

        if (int.TryParse(entrada, out valor) && valor >= minimo)
        {
            return valor;
        }

        Console.WriteLine($"Debe ingresar un número entero mayor o igual a {minimo}.");
    }
}

static int LeerCoordenada(string mensaje, int n)
{
    int valor;

    while (true)
    {
        Console.Write(mensaje);
        string? entrada = Console.ReadLine();

        if (int.TryParse(entrada, out valor) && valor >= 0 && valor < n)
        {
            return valor;
        }

        Console.WriteLine($"La coordenada debe estar entre 0 y {n - 1}.");
    }
}