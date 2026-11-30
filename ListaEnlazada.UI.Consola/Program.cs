using System;
using ListaEnlazada.Logica;

namespace EDD_ListaEnlazada
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Proyecto Estructura de Datos: Lista Enlazada Simple");
            Nodo prueba = new Nodo(10);
            Console.WriteLine($"Nodo inicializado con valor: {prueba.Dato}");
        }
    }
}