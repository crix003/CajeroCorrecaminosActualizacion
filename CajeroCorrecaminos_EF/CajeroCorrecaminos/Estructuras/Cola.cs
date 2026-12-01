using System.Collections;

namespace CajeroCorrecaminos.Estructuras
{
    // Cola (FIFO: primero en entrar, primero en salir) implementada con nodos enlazados.
    // Mantiene dos punteros (frente y final) para que Encolar y Desencolar sean O(1);
    // un arreglo estático ordenado necesitaría desplazar elementos (O(n)) o reservar
    // de antemano la capacidad del peor pico.
    // Uso en el proyecto: cola de llegada de transacciones y cola de reintentos.
    public class Cola<T> : IEnumerable<T>
    {
        private Nodo<T>? frente;
        private Nodo<T>? final;

        public int Cantidad { get; private set; }

        public bool EstaVacia => frente == null;

        // Inserta al final de la cola. O(1).
        public void Encolar(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato);

            if (final == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                final.Siguiente = nuevo;
                final = nuevo;
            }

            Cantidad++;
        }

        // Saca y devuelve el elemento del frente (el que llegó primero). O(1).
        public T Desencolar()
        {
            if (frente == null)
                throw new InvalidOperationException("La cola está vacía.");

            T dato = frente.Dato;
            frente = frente.Siguiente;

            if (frente == null)
                final = null;   // la cola quedó vacía: ambos punteros deben anularse

            Cantidad--;
            return dato;
        }

        // Mira el elemento del frente sin sacarlo (peek).
        public T VerFrente()
        {
            if (frente == null)
                throw new InvalidOperationException("La cola está vacía.");

            return frente.Dato;
        }

        public void Vaciar()
        {
            frente = null;
            final = null;
            Cantidad = 0;
        }

        // Recorre del frente hacia el final (orden de atención).
        public IEnumerator<T> GetEnumerator()
        {
            Nodo<T>? actual = frente;
            while (actual != null)
            {
                yield return actual.Dato;
                actual = actual.Siguiente;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
