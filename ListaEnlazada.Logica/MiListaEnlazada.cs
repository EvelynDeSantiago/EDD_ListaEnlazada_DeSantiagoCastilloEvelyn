using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ListaEnlazada.Logica
{
    public class MiListaEnlazada
    {
        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;
        public bool EstaVacia => _cantidad == 0;
        public int Cantidad => _cantidad;

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }
        //Metodo auixiliar para formatear tiempos

        protected string FormatearTiempo(Stopwatch sw)
        {
            TimeSpan ts = sw.Elapsed;
            long nanosegundosTotales = (long)(sw.Elapsed.TotalNanoseconds);
            long nanosegundosRestantes = nanosegundosTotales % 1_000_000;

            return $"Tiempo: {ts.Minutes} min, {ts.Seconds} seg, {ts.Milliseconds} ms, {nanosegundosRestantes} ns (Total ns: {nanosegundosTotales:N0})";

        }
        // 1. Agregar() al fnal en 0(1) al puntero_fin
        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);
            if (EstaVacia)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }
        // 2. Insertar() en una poosición especifica (base 0)
        public bool Insertar(int posicion, int dato)
        {
            if (posicion < 0 || posicion > _cantidad)
                return false;
            if (posicion == _cantidad)
            {
                Agregar(dato);
                return true; ;
            }
            Nodo nuevo = new Nodo(dato);

            if(posicion == _cantidad)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
                if (_fin == null) _fin = nuevo;
            }
            else
            {
                Nodo? actual = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual!.Siguiente;
                }
                nuevo.Siguiente = actual!.Siguiente;
                actual.Siguiente = nuevo;
            }
            _cantidad++;
            return true;
        }
        // 3. Eliminar() x posicion (base 0)
        public bool EliminarPorPosicion(int posicion)
        {
            if (EstaVacia || posicion < 0 || posicion >= _cantidad)
                return false;

            if (posicion == 0)
            {
                _inicio = _inicio!.Siguiente;
                if (_inicio == null) _fin = null;
            }
            else
            {
                Nodo actual = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual!.Siguiente;
                }
                actual!.Siguiente = actual.Siguiente!.Siguiente;
                if (actual.Siguiente == null)
                {
                    _fin = actual;
                }
            }

            _cantidad--;
            return true;
        }
        //3b. Eliminar() x valor (primera ocurrencia
        public bool EliminarPorValor(int valor)
        {
            if (EstaVacia) return false;

            if (_inicio.Dato == valor)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null) _fin = null;
                _cantidad--;
                return true;
            }
            Nodo actual = _inicio;
            while (actual!.Siguiente != null && actual.Siguiente.Dato != valor)
            {
                actual = actual.Siguiente;
            }
            if (actual.Siguiente != null)
            { 
                if (actual.Siguiente == null)
                {
                    _fin = actual;
                }
                actual.Siguiente = actual.Siguiente.Siguiente;
                _cantidad--;
                return true;
            }
            return false;
        }
        // 4. Cambiar() el valor en una posicion determinada
        public bool Cambiar(int posicion, int nuevoValor)
        {
            if (EstaVacia || posicion < 0 || posicion >= _cantidad)
                return false;

            Nodo actual = _inicio;
            for (int i = 0; i < posicion; i++)
            {
                actual = actual!.Siguiente;
            }
            actual!.Dato = nuevoValor;
            return true;
        }
        //5. Llenar() automaticamente con valores aleatorios
        public string Llenar(int cantidadElementos, int min = 1, int max = 1000000)
        {
            Stopwatch sw = Stopwatch.StartNew();
            Random rnd = new Random();

            //Limpiar lista previa
            _inicio = null;
            _fin = null;
            _cantidad = 0;

            for(int i = 0; i < cantidadElementos; i++)
            {
                Agregar(rnd.Next(min, max + 1));
            }
            sw.Stop(); 
            return $"Se generaron {_cantidad:N0} nodos.\n{FormatearTiempo(sw)}";

        }
        // 6. ToString() para mostrar la lista
        public override string ToString()
        {
            if(EstaVacia)
                return "La lista está vacía.";

            StringBuilder sb = new StringBuilder();
            Nodo actual = _inicio;
            int contador = 0;

            while(actual != null)
            {
                sb.Append(actual.Dato);
                if (actual.Siguiente != null)
                    sb.Append(" -> ");

                actual = actual.Siguiente;
                contador++;

                //Proteccion para consola en purebas de +500,000 reg

                if(contador == 500 && _cantidad > 500)
                {
                    sb.Append($" ... [Se omiten {_cantidad - 500:N0} nodos en pantalla para evitar desbordamiento de consola] -> {_fin!.Dato}");
                    break;
                }
            }
            return sb.ToString();
        }
        // 7. EsPar(int numero)
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }
        // 8. EsPrimo(int numero)
        public bool EsPrimo(int numero)
        {
            if (numero <= 1) return false;
            if (numero == 2) return false;
            if (numero % 2 == 0) return false;

            int limite = (int)Math.Sqrt(numero);
            for(int i = 3; i <= limite; i += 2)
            {
                if (numero % i == 0)
                    return false;
            }
            return true;
        }
        // 9. ObtenerPares() devuelve una nueva MiListaEnlazada con los pares
        public MiListaEnlazada ObtenerPares(out string tiempoEjecucion)
        {
            Stopwatch sw = Stopwatch.StartNew();
            MiListaEnlazada listaPares = new MiListaEnlazada();
            Nodo actual = _inicio;
            
            while (actual != null)
            {
                if (EsPar(actual.Dato))
                {
                    listaPares.Agregar(actual.Dato);
                }
                actual = actual.Siguiente;
            }
            sw.Stop();
            tiempoEjecucion = FormatearTiempo(sw);
            return listaPares;
        }
        //10. ObtenerPrimos() devuelve una nueva MiListaEnlazada con los primos
        public MiListaEnlazada ObtenerPrimos(out string tiempoEjecucion)
        {
            Stopwatch sw = Stopwatch.StartNew();
            MiListaEnlazada listaPrimos = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                {
                    listaPrimos.Agregar(actual.Dato);
                }
                actual = actual.Siguiente;
            }
            sw.Stop();
            tiempoEjecucion = FormatearTiempo(sw);
            return listaPrimos;
        }
    }

}

