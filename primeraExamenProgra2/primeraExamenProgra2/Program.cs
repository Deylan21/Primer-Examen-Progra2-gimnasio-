// Gimnasio solidarista "El Buen Samaritano"
// control de membresias y pagos 
// tipos de membresias
// 1. Basica 10,000 colones al mes 2. Premium 15,000 colones al mes 3. VIP 20,000 colones al mes
// catalogo y una matriz de operaciones o registro, utilizando funciones para las prinicipales operaciones
string[] Nombre = new string[10];
int[] Membresia = new int[10];
string[] fecha = new string[10];
Boolean salida = true;

void registrarCliente()
{
    for (int i = 0; i < Nombre.Length; i++)
    {
        if (string.IsNullOrEmpty(Nombre[i]))
        {
            Console.WriteLine("Ingrese el nombre del cliente: ");
            Nombre[i] = Console.ReadLine();
            Console.WriteLine("Ingrese la fecha en el que el cliente se registra: ");
            fecha[i] = Console.ReadLine();
            Console.WriteLine("Ingrese el tipo de membresia (1.Basica, 2.Premium, 3.VIP): ");
            int tipo = int.Parse(Console.ReadLine());
            switch (tipo)
            {
                case 1:
                    Membresia[i] = 10000;
                    operacionCobrar(Membresia[i]);
                    break;
                case 2:
                    Membresia[i] = 15000;
                    operacionCobrar(Membresia[i]);
                    break;
                case 3:
                    Membresia[i] = 20000;
                    operacionCobrar(Membresia[i]);
                    break;
                default:
                    Console.WriteLine("Tipo de membresía no válido. Se asignará Básica por defecto.");
                    Membresia[i] = 10000;
                    operacionCobrar(Membresia[i]);
                    break;
            }
            break; 
        }
    }
}

void operacionCobrar(int membresia)
{
    Console.WriteLine($"Se ha cobrado la membresía por {membresia} colones.");
}

void mostrarClientes()
{
    Console.WriteLine("Lista de clientes registrados:");
    for (int i = 0; i < Nombre.Length; i++)
    {
        if (!string.IsNullOrEmpty(Nombre[i]))
        {
            Console.WriteLine($"Cliente: {Nombre[i]}, Membresía: {Membresia[i]} colones , Registrado: {fecha[i]}");
        }
    }
}

void mostrarEspaciosDisponibles()
{
    int disponibles = 0;
    for (int i = 0; i < Nombre.Length; i++)
    {
        if (string.IsNullOrEmpty(Nombre[i]))
        {
            disponibles++;
        }
    }
    Console.WriteLine($"Espacios disponibles para nuevos clientes: {disponibles}");
}

// MENÚ PRINCIPAL
Console.Clear();
Console.WriteLine("--BIENVENIDO AL SISTEMA DE EL GIMNASIO ´EL BUEN SAMARITANO'---");

do
{
    Console.WriteLine("\nSeleccione una opción:");
    Console.WriteLine("1. Registrar cliente");
    Console.WriteLine("2. Mostrar clientes");
    Console.WriteLine("3. Mostrar espacios disponibles");
    Console.WriteLine("4. Salir");
    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            registrarCliente();
            break;
        case "2":
            mostrarClientes();
            break;
        case "3":
            mostrarEspaciosDisponibles();
            break;
        case "4":
            Console.WriteLine("Gracias por usar el sistema!");
            salida = false;
            break;
        default:
            Console.WriteLine("Opción no válida. Intente de nuevo.");
            break;
    }

} while (salida);
//este sistema el problema que resuelve es poder registrar clientes, sus membresias y fechas de registro, y cobrar las membresias correspondientes a las fechas correspondientes
//es suficiente crear una vector principal nada mas porque en el documento dice que para un maximo de 10 clientes, al ser un programa mas amplio, si debe ser una matriz, pero en este caso no es necesario.
/*/1. ¿Qué ventaja tuvo usar una matriz y un vector enlazados en lugar de estructuras más complejas? Son fáciles de usar, ocupan menos memoria y son perfectos para sistemas pequeños como este.

2. ¿Por qué el índice numérico de la matriz evita inconsistencias al buscar por texto? 
Porque el número siempre es exacto, mientras que el texto puede tener errores de escritura.

3. ¿Qué fue lo más difícil del análisis y cómo lo resolvió? 
Organizar los datos sin repetir espacios. 
Lo resolví validando con IsNullOrEmpty.

4. Si el sistema tuviera que exportar los datos a Excel, ¿qué estructura o formato usaría y por qué? 
Usaría CSV porque es simple, compatible con Excel y fácil de generar desde C#.

5. Mencione dos habilidades de programación que fortaleció con este examen.
Validación con do-while y uso de funciones con parámetros para organizar mejor el código./*/