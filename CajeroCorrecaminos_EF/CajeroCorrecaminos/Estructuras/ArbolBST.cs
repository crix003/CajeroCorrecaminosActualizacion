namespace CajeroCorrecaminos.Estructuras
{
    // Árbol Binario de Búsqueda (BST) indexado por una clave entera.
    // Uso en el proyecto: índice de operaciones por código de operación, de modo que
    // una consulta no recorra todo el registro (promedio O(log n) si el árbol está
    // razonablemente equilibrado; peor caso O(n) si las claves llegan ya ordenadas).
    // Todas las operaciones son ITERATIVAS (no recursivas) para no desbordar la pila
    // de llamadas con cientos de miles de nodos; los recorridos usan Pila<T> y Cola<T>
    // propias del proyecto.
    public class ArbolBST<T>
    {
        private class NodoArbol
        {
            public int Clave;
            public T Valor;
            public NodoArbol? Izquierdo;
            public NodoArbol? Derecho;

            public NodoArbol(int clave, T valor)
            {
                Clave = clave;
                Valor = valor;
            }
        }

        private NodoArbol? raiz;
        private int altura;     // se actualiza en Insertar: consultarla cuesta O(1)

        public int Cantidad { get; private set; }

        public bool EstaVacio => raiz == null;

        // Inserta (clave, valor). Devuelve false si la clave ya existía (no se duplica).
        // Mientras desciende cuenta el nivel del nodo nuevo para mantener la altura al día.
        public bool Insertar(int clave, T valor)
        {
            if (raiz == null)
            {
                raiz = new NodoArbol(clave, valor);
                Cantidad++;
                altura = 1;
                return true;
            }

            NodoArbol actual = raiz;
            int nivel = 1;      // nivel de 'actual' (la raíz es el nivel 1)
            while (true)
            {
                if (clave == actual.Clave) return false;

                nivel++;        // nivel que tendría el hijo nuevo
                if (clave < actual.Clave)
                {
                    if (actual.Izquierdo == null)
                    {
                        actual.Izquierdo = new NodoArbol(clave, valor);
                        Cantidad++;
                        if (nivel > altura) altura = nivel;
                        return true;
                    }
                    actual = actual.Izquierdo;
                }
                else
                {
                    if (actual.Derecho == null)
                    {
                        actual.Derecho = new NodoArbol(clave, valor);
                        Cantidad++;
                        if (nivel > altura) altura = nivel;
                        return true;
                    }
                    actual = actual.Derecho;
                }
            }
        }

        // Busca por clave. 'comparaciones' cuenta los nodos visitados (para medir el costo).
        public T? Buscar(int clave, out int comparaciones)
        {
            comparaciones = 0;
            NodoArbol? actual = raiz;

            while (actual != null)
            {
                comparaciones++;
                if (clave == actual.Clave) return actual.Valor;
                actual = clave < actual.Clave ? actual.Izquierdo : actual.Derecho;
            }

            return default;
        }

        // Claves de los nodos visitados al buscar 'clave' (para dibujar el camino en pantalla).
        public List<int> CaminoDeBusqueda(int clave)
        {
            List<int> camino = new List<int>();
            NodoArbol? actual = raiz;

            while (actual != null)
            {
                camino.Add(actual.Clave);
                if (clave == actual.Clave) break;
                actual = clave < actual.Clave ? actual.Izquierdo : actual.Derecho;
            }

            return camino;
        }

        // Recorrido en orden (izquierdo, nodo, derecho): entrega las claves ORDENADAS.
        // Iterativo con una Pila propia en lugar de recursión. Se detiene en 'limite' elementos.
        public List<KeyValuePair<int, T>> EnOrden(int limite = int.MaxValue)
        {
            List<KeyValuePair<int, T>> resultado = new List<KeyValuePair<int, T>>();
            Pila<NodoArbol> pendientes = new Pila<NodoArbol>();
            NodoArbol? actual = raiz;

            while ((actual != null || !pendientes.EstaVacia) && resultado.Count < limite)
            {
                while (actual != null)
                {
                    pendientes.Apilar(actual);
                    actual = actual.Izquierdo;
                }

                actual = pendientes.Desapilar();
                resultado.Add(new KeyValuePair<int, T>(actual.Clave, actual.Valor));
                actual = actual.Derecho;
            }

            return resultado;
        }

        // Altura = número de niveles (árbol vacío = 0). Se mantiene en Insertar, así que es O(1).
        public int Altura() => altura;

        // Misma altura, pero recalculada recorriendo el árbol por niveles con una Cola propia (O(n)).
        // Sirve para comprobar (casos de prueba) que la altura mantenida en Insertar es correcta.
        public int AlturaPorNiveles()
        {
            if (raiz == null) return 0;

            Cola<NodoArbol> nivel = new Cola<NodoArbol>();
            nivel.Encolar(raiz);
            int niveles = 0;

            while (!nivel.EstaVacia)
            {
                int enEsteNivel = nivel.Cantidad;
                for (int i = 0; i < enEsteNivel; i++)
                {
                    NodoArbol nodo = nivel.Desencolar();
                    if (nodo.Izquierdo != null) nivel.Encolar(nodo.Izquierdo);
                    if (nodo.Derecho != null) nivel.Encolar(nodo.Derecho);
                }
                niveles++;
            }

            return niveles;
        }

        public int? Minimo()
        {
            if (raiz == null) return null;
            NodoArbol actual = raiz;
            while (actual.Izquierdo != null) actual = actual.Izquierdo;
            return actual.Clave;
        }

        public int? Maximo()
        {
            if (raiz == null) return null;
            NodoArbol actual = raiz;
            while (actual.Derecho != null) actual = actual.Derecho;
            return actual.Clave;
        }

        // Nodos de los primeros 'maxNivel + 1' niveles, con su posición en un árbol completo
        // (raíz = 1, hijo izquierdo = 2i, hijo derecho = 2i+1). Sirve solo para dibujar.
        public List<(int Clave, int Nivel, int Indice)> NodosParaDibujo(int maxNivel)
        {
            List<(int Clave, int Nivel, int Indice)> lista = new List<(int Clave, int Nivel, int Indice)>();
            if (raiz == null) return lista;

            Cola<(NodoArbol Nodo, int Nivel, int Indice)> pendientes = new Cola<(NodoArbol Nodo, int Nivel, int Indice)>();
            pendientes.Encolar((raiz, 0, 1));

            while (!pendientes.EstaVacia)
            {
                (NodoArbol nodo, int nivel, int indice) = pendientes.Desencolar();
                lista.Add((nodo.Clave, nivel, indice));

                if (nivel < maxNivel)
                {
                    if (nodo.Izquierdo != null) pendientes.Encolar((nodo.Izquierdo, nivel + 1, indice * 2));
                    if (nodo.Derecho != null) pendientes.Encolar((nodo.Derecho, nivel + 1, indice * 2 + 1));
                }
            }

            return lista;
        }
    }
}
