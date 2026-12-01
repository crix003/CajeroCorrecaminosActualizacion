using System.Collections;

namespace CajeroCorrecaminos.Estructuras
{
    // Lista enlazada circular simple: el último nodo apunta al primero.
    // Uso en el proyecto: turnos rotativos del temporizador de reintentos entre agencias
    // con conectividad intermitente (Tema 3).
    // Como el recorrido nunca termina por sí mismo, TODA iteración se limita con
    // Cantidad (una vuelta) o con un contador máximo, para evitar bucles infinitos.
    public class ListaCircular<T> : IEnumerable<T>
    {
        private Nodo<T>? ultimo;    // ultimo.Siguiente es el primero
        private Nodo<T>? actual;    // cursor del turno vigente

        public int Cantidad { get; private set; }

        public bool EstaVacia => ultimo == null;

        public void Agregar(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato);

            if (ultimo == null)
            {
                nuevo.Siguiente = nuevo;     // se apunta a sí mismo
                ultimo = nuevo;
                actual = nuevo;
            }
            else
            {
                nuevo.Siguiente = ultimo.Siguiente;
                ultimo.Siguiente = nuevo;
                ultimo = nuevo;
            }

            Cantidad++;
        }

        // Elemento en el que está el cursor.
        public T Actual
        {
            get
            {
                if (actual == null)
                    throw new InvalidOperationException("La lista circular está vacía.");
                return actual.Dato;
            }
        }

        // Mueve el cursor al siguiente nodo (si estaba en el último, vuelve al primero).
        public T Avanzar()
        {
            if (actual == null)
                throw new InvalidOperationException("La lista circular está vacía.");

            actual = actual.Siguiente;
            return actual!.Dato;
        }

        // Una sola vuelta, empezando en el primero. Nunca es infinito.
        public IEnumerator<T> GetEnumerator()
        {
            if (ultimo == null) yield break;

            Nodo<T> recorrido = ultimo.Siguiente!;
            for (int i = 0; i < Cantidad; i++)
            {
                yield return recorrido.Dato;
                recorrido = recorrido.Siguiente!;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
