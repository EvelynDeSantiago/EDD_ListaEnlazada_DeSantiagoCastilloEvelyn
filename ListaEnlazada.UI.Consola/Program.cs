using System;
using ListaEnlazada.Logica;

using System;

namespace EDD_ListaEnlazada
{
    class Program
    {
        static void Main(string[] args)
        {
            MiListaEnlazada lista = new MiListaEnlazada();
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("==========================================================");
                Console.WriteLine("   GESTIÓN DE LISTA ENLAZADA SIMPLE (Nodos Dinámicos)");
                Console.WriteLine($"   Elementos actuales en lista: {lista.Cantidad:N0}");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1.  Agregar");
                Console.WriteLine("2.  Insertar");
                Console.WriteLine("3.  Eliminar");
                Console.WriteLine("4.  Cambiar");
                Console.WriteLine("5.  Mostrar Lista");
                Console.WriteLine("6.  Llenar Aleatoriamente");
                Console.WriteLine("7.  Obtener Pares");
                Console.WriteLine("8.  Obtener Primos");
                Console.WriteLine("9.  Búsqueda Secuencial");
                Console.WriteLine("10. Búsqueda Mejorada");
                Console.WriteLine("11. Buscar Todos");
                Console.WriteLine("12. Ordenamiento Burbuja");
                Console.WriteLine("13. Ordenamiento Selección");
                Console.WriteLine("14. Ordenamiento Inserción");
                Console.WriteLine("15. Salir");
                Console.WriteLine("==========================================================");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida. Presione una tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1: // Agregar
                        Console.Write("Ingrese el número entero a agregar: ");
                        if (int.TryParse(Console.ReadLine(), out int valAgregar))
                        {
                            lista.Agregar(valAgregar);
                            Console.WriteLine("Elemento agregado al final.");
                        }
                        break;

                    case 2: // Insertar
                        Console.Write("Ingrese la posición (base 0): ");
                        bool posOk = int.TryParse(Console.ReadLine(), out int posInsertar);
                        Console.Write("Ingrese el valor entero: ");
                        bool valOk = int.TryParse(Console.ReadLine(), out int valInsertar);

                        if (posOk && valOk && lista.Insertar(posInsertar, valInsertar))
                            Console.WriteLine("Elemento insertado correctamente.");
                        else
                            Console.WriteLine("Error: Posición fuera de rango o dato inválido.");
                        break;

                    case 3: // Eliminar
                        Console.WriteLine("¿Cómo desea eliminar? [1] Por Posición  [2] Por Valor");
                        string? subOp = Console.ReadLine();
                        if (subOp == "1")
                        {
                            Console.Write("Ingrese la posición a eliminar (base 0): ");
                            if (int.TryParse(Console.ReadLine(), out int posElim) && lista.EliminarPorPosicion(posElim))
                                Console.WriteLine("Nodo eliminado por posición.");
                            else
                                Console.WriteLine("No se pudo eliminar (posición inválida o lista vacía).");
                        }
                        else if (subOp == "2")
                        {
                            Console.Write("Ingrese el valor a eliminar: ");
                            if (int.TryParse(Console.ReadLine(), out int valElim) && lista.EliminarPorValor(valElim))
                                Console.WriteLine("Primera aparición del valor eliminada.");
                            else
                                Console.WriteLine("El valor no se encontró en la lista.");
                        }
                        break;

                    case 4: // Cambiar
                        Console.Write("Ingrese la posición a modificar (base 0): ");
                        bool posCambOk = int.TryParse(Console.ReadLine(), out int posCambiar);
                        Console.Write("Ingrese el nuevo valor: ");
                        bool valCambOk = int.TryParse(Console.ReadLine(), out int nuevoVal);

                        if (posCambOk && valCambOk && lista.Cambiar(posCambiar, nuevoVal))
                            Console.WriteLine("Valor actualizado correctamente.");
                        else
                            Console.WriteLine("Error: Posición inválida.");
                        break;

                    case 5: // Mostrar Lista
                        Console.WriteLine("Contenido de la lista:");
                        Console.WriteLine(lista.ToString());
                        break;

                    case 6: // Llenar Aleatoriamente
                        Console.Write("¿Cuántos elementos desea generar? (Ej. 500000): ");
                        if (int.TryParse(Console.ReadLine(), out int cant) && cant > 0)
                        {
                            Console.Write("Valor mínimo (Enter para 1): ");
                            string? minStr = Console.ReadLine();
                            int min = string.IsNullOrWhiteSpace(minStr) ? 1 : int.Parse(minStr);

                            Console.Write("Valor máximo (Enter para 1000000): ");
                            string? maxStr = Console.ReadLine();
                            int max = string.IsNullOrWhiteSpace(maxStr) ? 1000000 : int.Parse(maxStr);

                            Console.WriteLine("Generando nodos...");
                            string resultadoLlenado = lista.Llenar(cant, min, max);
                            Console.WriteLine(resultadoLlenado);
                        }
                        break;

                    case 7: // Obtener Pares
                        MiListaEnlazada pares = lista.ObtenerPares(out string tiempoPares);
                        Console.WriteLine($"Números pares encontrados: {pares.Cantidad:N0}");
                        Console.WriteLine(tiempoPares);
                        Console.WriteLine($"Lista de pares: {pares}");
                        break;

                    case 8: // Obtener Primos
                        MiListaEnlazada primos = lista.ObtenerPrimos(out string tiempoPrimos);
                        Console.WriteLine($"Números primos encontrados: {primos.Cantidad:N0}");
                        Console.WriteLine(tiempoPrimos);
                        Console.WriteLine($"Lista de primos: {primos}");
                        break;

                    case 9: // Búsqueda Secuencial
                        Console.Write("Ingrese el valor a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int valBusq1))
                        {
                            Console.WriteLine(lista.BusquedaSecuencial(valBusq1));
                        }
                        break;

                    case 10: // Búsqueda Mejorada
                        Console.Write("Ingrese el valor a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int valBusq2))
                        {
                            Console.WriteLine(lista.BusquedaSecuencialMejorada(valBusq2));
                        }
                        break;

                    case 11: // Buscar Todos
                        Console.Write("Ingrese el valor a buscar en toda la lista: ");
                        if (int.TryParse(Console.ReadLine(), out int valBusqTodos))
                        {
                            Console.WriteLine(lista.BuscarTodos(valBusqTodos));
                        }
                        break;

                    case 12: // Ordenamiento Burbuja
                        Console.WriteLine("Ejecutando Ordenamiento Burbuja (esto puede tardar si hay +500,000 nodos)...");
                        Console.WriteLine(lista.OrdenamientoBurbuja());
                        break;

                    case 13: // Ordenamiento Selección
                        Console.WriteLine("Ejecutando Ordenamiento Selección (esto puede tardar si hay +500,000 nodos)...");
                        Console.WriteLine(lista.OrdenamientoSeleccion());
                        break;

                    case 14: // Ordenamiento Inserción
                        Console.WriteLine("Ejecutando Ordenamiento Inserción (esto puede tardar si hay +500,000 nodos)...");
                        Console.WriteLine(lista.OrdenamientoInsercion());
                        break;

                    case 15:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 15)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                }

            } while (opcion != 15);
        }
    }
}