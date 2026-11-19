// ============================================================
// SISTEMA DE INVENTARIO - Clase 1.1
// Estado: Mensaje de bienvenida
// ============================================================

using System.Reflection;

var assembly = Assembly.GetExecutingAssembly();
var version = assembly.GetName().Version;

if(args.Length > 0)
{
    switch (args[0].ToLower())
    {
        case "--help":
        MostrarAyuda();
        Environment.Exit(0);
        break;

        case "--version":
        Console.WriteLine($"InventarioApp v:[{version}]");
        Environment.Exit(0);
        break;

        default:
        Console.WriteLine($"Error: Comando desconocido '{args[0]}'");
        Console.WriteLine("use --help para ver los comando disponibles");
        Environment.Exit(2);
        break;
    }
}

// MostarBanner();

int cantidadProductos = 0;
decimal valorTotalDelInventario = 0.00m;
bool sistemaActivo = true;
string nombreSistema = "Sistema de Gestion De Inventario";

Console.WriteLine("Estado del Sistema");
Console.WriteLine($"Nombre: {nombreSistema}");
Console.WriteLine($"Productos Registrados: {cantidadProductos}");
Console.WriteLine($"Valor total del inventario: {valorTotalDelInventario:N2}");
Console.WriteLine($"Sistema activo: {(sistemaActivo ? "Si" : "No")}");

Console.Write("Ingresa la cantidad de productos: ");
string? entradaCantidad = Console.ReadLine();

if(int.TryParse(entradaCantidad, out int nuevaCantidadProducto))
{
    Console.WriteLine($"Cantidad valida: {nuevaCantidadProducto}");
    cantidadProductos = nuevaCantidadProducto;
}
else
{
    Console.WriteLine("Error: debe ingresar un numero entero");
}

Console.Write("Ingresa nuevo precio:");
string? entradaPrecio = Console.ReadLine();

if(decimal.TryParse(entradaPrecio, out decimal nuevoPrecio))
{
    Console.WriteLine($"Precio Valido: {nuevoPrecio:N2}");
    valorTotalDelInventario = cantidadProductos * nuevoPrecio;
    Console.WriteLine($"Valor Total del inventario actualizado: ${valorTotalDelInventario:N2}");
}
else
{
    Console.WriteLine("Error: debe ingresar un numer decimal");
}



Console.Write("Ingrese un comando (o 'salir' para terminar):");
string? entrada = Console.ReadLine();

if(string.IsNullOrWhiteSpace(entrada) || entrada.ToLower() == "salir")
{
    Console.WriteLine("Hasta Luego! =)");
    Environment.Exit(0);
}

// Console.WriteLine("Estado: Proyecto inicializado");
// Console.WriteLine("Estructura del Proyecto");
// Console.WriteLine(" InventarioApp/");
// Console.WriteLine(" |--Program.cs");
// Console.WriteLine(" |--InventarioApp.csproj");
// Console.WriteLine(" |--gitignore");
// Console.WriteLine(" |--README.md");
// Console.WriteLine(" |--src/");
// Console.WriteLine("  |--models");
// Console.WriteLine("Configuracion .csproj");
// Console.WriteLine("Carpeta src/ creada");
// Console.WriteLine("Metadatos Configurados");
// Console.WriteLine();
// Console.WriteLine("Proximo paso: Agregar argumentos CLI y configuracion de repositorio en GitHub");
// Console.WriteLine("");
// Console.WriteLine("Proximo paso. Checkpoint");


// ================ Funciones  ================

void MostarBanner(){
    
Console.WriteLine("==========================================");
Console.WriteLine("    SISTEMA DE GESTIÓN DE INVENTARIO      ");
Console.WriteLine("==========================================");
Console.WriteLine();
Console.WriteLine($"Plataforma: {Environment.OSVersion}");
Console.WriteLine($".NET Version: {Environment.Version}");
Console.WriteLine();
}

void MostrarAyuda(){
    Console.WriteLine("USO: InvetnarioApp [comando] [opciones]");
    Console.WriteLine("");
    Console.WriteLine("COMANDOS:");
    Console.WriteLine("  --help, -h        Muestra esta ayuda");
    Console.WriteLine("  --version, -v     Muestra la version");
    Console.WriteLine("");
    Console.WriteLine("EJEMPLOS:");
    Console.WriteLine("dotnet run -- --help");
    Console.WriteLine("dotnet run -- --version");
}