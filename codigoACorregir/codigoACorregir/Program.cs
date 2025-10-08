using System;

class Program
{
    static void Main()
    {
        string[] catalogo = { "A", "B", "C", "D", "E" };
        double[] precios = { 10.0, 15.0, 20.0, 25.0, 30.0 };
        int[,] registros = new int[50, 3];
        int contador = 0;

        int opcion = 0;
        do
        {
            Console.WriteLine("\n--- MENÚ ---");
            Console.WriteLine("1. Registrar evento");
            Console.WriteLine("2. Mostrar registros");
            Console.WriteLine("3. Calcular total");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    // Antes se pasaba el contador por valor y se incrementaba afuera
                    // Ahora se actualiza dentro del método y se retorna
                    if (contador < registros.GetLength(0))
                    {
                        contador = RegistrarEvento(registros, catalogo, precios, contador);
                    }
                    else
                    {
                        Console.WriteLine("Ya no se pueden registrar más eventos.");
                    }
                    break;

                case 2:
                    Console.Clear();
                    MostrarRegistros(registros, catalogo, contador);
                    break;

                case 3:
                    CalcularTotal(registros, precios, contador);
                    break;

                case 4:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (opcion != 4);
    }

    static int RegistrarEvento(int[,] matriz, string[] catalogo, double[] precios, int contador)
    {
        string codigo;
        int pos = -1;

        // Antes se validaba el código solo una vez
        // Ahora se repite hasta que el código sea válido
        do
        {
            Console.Write("Ingrese código (ej: A, B, C...): ");
            codigo = Console.ReadLine();

            for (int i = 0; i < catalogo.Length; i++)
            {
                // Antes se comparaba con sensibilidad a mayúsculas
                // Ahora se convierte todo a mayúscula para comparar sin problema
                if (catalogo[i] == codigo.ToUpper())
                {
                    pos = i;
                    break;
                }
            }

            if (pos == -1)
                Console.WriteLine("Código no válido. Intente de nuevo.");

        } while (pos == -1);

        Console.Write("Cantidad: ");
        // Antes se usaba double y luego se convertía a int
        // Ahora se pide directamente como int
        int cantidad = Convert.ToInt32(Console.ReadLine());

        matriz[contador, 0] = pos;
        matriz[contador, 1] = cantidad;
        matriz[contador, 2] = 1;

        Console.WriteLine("Evento registrado.");
        return contador + 1;
    }

    static void MostrarRegistros(int[,] matriz, string[] catalogo, int contador)
    {
        Console.WriteLine("\n--- REGISTROS ---");
        for (int i = 0; i < contador; i++)
        {
            int codigoIndex = matriz[i, 0];
            int cantidad = matriz[i, 1];
            // Antes solo se mostraba el nombre del ítem
            // Ahora también se muestra la cantidad
            Console.WriteLine($"Item: {catalogo[codigoIndex]} | Cantidad: {cantidad}");
        }
    }

    static void CalcularTotal(int[,] matriz, double[] precios, int contador)
    {
        double total = 0;
        for (int i = 0; i < contador; i++)
        {
            int codigoIndex = matriz[i, 0];
            int cantidad = matriz[i, 1];
            // Se usa el índice para buscar el precio en el vector
            total += precios[codigoIndex] * cantidad;
        }
        Console.WriteLine($"\nTotal acumulado: {total} colones.");
    }
}
