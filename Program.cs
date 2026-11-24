// ============================================================
// SISTEMA DE INVENTARIO - Clase 1.1
// Estado: Mensaje de bienvenida
// ============================================================

using System.Reflection;

var assembly = Assembly.GetExecutingAssembly();
var version = assembly.GetName().Version;

int cantidadProductos = 0;
decimal valorTotalInventario = 0.00m;
bool sistemaActivo = true;
string nombreSistema = "Sistema de Gestion De Inventario";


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


MostrarBanner();
Console.WriteLine("Comandos disponibles: listar, agregar, buscar, salir");
Console.WriteLine();
 
while (sistemaActivo)
{
    Console.Write("inventario> ");
    string? entrada = Console.ReadLine();
    string comando = entrada?.Trim().ToLower() ?? "salir";

    switch (comando)
    {
        case "salir":
        case "exit":
        case "q":
            sistemaActivo = false;
            Console.WriteLine("¡Hasta luego!");
            break;
        case "listar":
            Console.WriteLine($"📦 Productos en inventario: {cantidadProductos}");
            Console.WriteLine($"💰 Valor total: ${valorTotalInventario:N2}");
            break;
        case "agregar":
            Console.WriteLine("📝 Función agregar (se implementará en Módulo 3)");
            break;
        case "buscar":
            Console.WriteLine("🔍 Función buscar (se implementará en Módulo 4)");
            break;
        case "":
            break;
        default:
            Console.WriteLine($"❌ Comando '{comando}' no reconocido");
            Console.WriteLine("   Use: listar, agregar, buscar, salir");
            break;
    }

    if (sistemaActivo)
        Console.WriteLine();
}

Environment.Exit(0);



// string? nombre = null;
// int longitud = string.IsNullOrEmpty(nombre) ? 0 : nombre.Length;
// Console.WriteLine($"longitu: {longitud}");


// Console.WriteLine("Estado del Sistema");
// Console.WriteLine($"Nombre: {nombreSistema}");
// Console.WriteLine($"Productos Registrados: {cantidadProductos}");
// Console.WriteLine($"Valor total del inventario: {valorTotalDelInventario:N2}");
// Console.WriteLine($"Sistema activo: {(sistemaActivo ? "Si" : "No")}");

// Console.Write("Ingresa la cantidad de productos: ");
// string? entradaCantidad = Console.ReadLine();

// if(int.TryParse(entradaCantidad, out int nuevaCantidadProducto))
// {
//     Console.WriteLine($"Cantidad valida: {nuevaCantidadProducto}");
//     cantidadProductos = nuevaCantidadProducto;
// }
// else
// {
//     Console.WriteLine("Error: debe ingresar un numero entero");
// }

// Console.Write("Ingresa nuevo precio:");
// string? entradaPrecio = Console.ReadLine();

// if(decimal.TryParse(entradaPrecio, out decimal nuevoPrecio))
// {
//     Console.WriteLine($"Precio Valido: {nuevoPrecio:N2}");
//     valorTotalDelInventario = cantidadProductos * nuevoPrecio;
//     Console.WriteLine($"Valor Total del inventario actualizado: ${valorTotalDelInventario:N2}");
// }
// else
// {
//     Console.WriteLine("Error: debe ingresar un numer decimal");
// }



// Console.Write("Ingrese un comando (o 'salir' para terminar):");
// string? entrada = Console.ReadLine();

// if(string.IsNullOrWhiteSpace(entrada) || entrada.ToLower() == "salir")
// {
//     Console.WriteLine("Hasta Luego! =)");
//     Environment.Exit(0);
// }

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

void MostrarBanner(){
    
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
    Console.WriteLine("OPCIONES:");
    Console.WriteLine("  --help, -h        Muestra esta ayuda");
    Console.WriteLine("  --version, -v     Muestra la version");
    Console.WriteLine("");
    Console.WriteLine("COMANDOS INTERACTIVOS:");
    Console.WriteLine("  listar           Lista productos del inventario");
    Console.WriteLine("  agregar          Agrega un nuevo producto");
    Console.WriteLine("  buscar           Busca productos");
    Console.WriteLine("  salir            Sale del programa");
    Console.WriteLine("EJEMPLOS:");
    Console.WriteLine("dotnet run -- --help");
    Console.WriteLine("dotnet run -- --version");
}