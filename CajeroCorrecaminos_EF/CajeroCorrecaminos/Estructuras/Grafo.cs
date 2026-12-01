namespace CajeroCorrecaminos.Estructuras
{
    // Conexión ponderada entre dos agencias. 'Activa' = false modela un enlace caído
    // (conectividad intermitente).
    public class Arista
    {
        public int Destino { get; }
        public int Peso { get; }
        public bool Activa { get; set; } = true;

        public Arista(int destino, int peso)
        {
            Destino = destino;
            Peso = peso;
        }
    }

    public record ResultadoRuta(List<int> Ruta, int Costo);

    // Grafo no dirigido y ponderado con LISTAS DE ADYACENCIA (una ListaEnlazada por vértice).
    // Uso en el proyecto: red de agencias y corresponsales; el peso de cada arista es el
    // costo de sincronización (minutos de enlace). Dijkstra calcula la ruta mínima usando
    // solo los enlaces activos.
    public class Grafo
    {
        private readonly List<string> nombres = new List<string>();
        private readonly List<ListaEnlazada<Arista>> adyacencia = new List<ListaEnlazada<Arista>>();

        public int CantidadVertices => nombres.Count;

        /// Sube cada vez que cambia la topología o el estado de un enlace; sirve para invalidar cachés
        /// (por ejemplo, la tabla de agencias en línea) sin que quien cambia el grafo tenga que avisar.
        public int Version { get; private set; }

        public IReadOnlyList<string> Nombres => nombres;

        public int AgregarVertice(string nombre)
        {
            nombres.Add(nombre);
            adyacencia.Add(new ListaEnlazada<Arista>());
            Version++;
            return nombres.Count - 1;
        }

        public int IndiceDe(string nombre) => nombres.IndexOf(nombre);

        // Agrega la conexión en ambos sentidos (grafo no dirigido). Devuelve false si es inválida.
        public bool AgregarArista(int a, int b, int peso)
        {
            if (!EsVertice(a) || !EsVertice(b) || a == b || peso <= 0) return false;
            if (BuscarArista(a, b) != null) return false;

            adyacencia[a].AgregarFinal(new Arista(b, peso));
            adyacencia[b].AgregarFinal(new Arista(a, peso));
            Version++;
            return true;
        }

        // Activa o desactiva el enlace en ambos sentidos.
        public bool CambiarEstado(int a, int b, bool activa)
        {
            Arista? ida = BuscarArista(a, b);
            Arista? vuelta = BuscarArista(b, a);
            if (ida == null || vuelta == null) return false;

            ida.Activa = activa;
            vuelta.Activa = activa;
            Version++;
            return true;
        }

        public bool EstaActiva(int a, int b) => BuscarArista(a, b)?.Activa ?? false;

        // Cada conexión una sola vez (a < b).
        public List<(int A, int B, int Peso, bool Activa)> Conexiones()
        {
            List<(int A, int B, int Peso, bool Activa)> lista = new List<(int A, int B, int Peso, bool Activa)>();
            for (int a = 0; a < adyacencia.Count; a++)
            {
                foreach (Arista arista in adyacencia[a])
                {
                    if (a < arista.Destino)
                        lista.Add((a, arista.Destino, arista.Peso, arista.Activa));
                }
            }
            return lista;
        }

        // Dijkstra O(V^2) sobre los enlaces activos. Devuelve null si no hay camino.
        public ResultadoRuta? RutaMinima(int origen, int destino)
        {
            if (!EsVertice(origen) || !EsVertice(destino)) return null;

            int n = nombres.Count;
            int[] distancia = new int[n];
            int[] previo = new int[n];
            bool[] visitado = new bool[n];
            Array.Fill(distancia, int.MaxValue);
            Array.Fill(previo, -1);
            distancia[origen] = 0;

            for (int paso = 0; paso < n; paso++)
            {
                int u = -1;
                for (int v = 0; v < n; v++)
                {
                    if (!visitado[v] && distancia[v] != int.MaxValue && (u == -1 || distancia[v] < distancia[u]))
                        u = v;
                }

                if (u == -1) break;          // lo que queda es inalcanzable
                visitado[u] = true;
                if (u == destino) break;

                foreach (Arista arista in adyacencia[u])
                {
                    if (!arista.Activa || visitado[arista.Destino]) continue;

                    int nueva = distancia[u] + arista.Peso;
                    if (nueva < distancia[arista.Destino])
                    {
                        distancia[arista.Destino] = nueva;
                        previo[arista.Destino] = u;
                    }
                }
            }

            if (distancia[destino] == int.MaxValue) return null;

            // Se reconstruye el camino de atrás hacia adelante con una Pila (LIFO invierte el orden).
            Pila<int> inversa = new Pila<int>();
            for (int v = destino; v != -1; v = previo[v])
                inversa.Apilar(v);

            List<int> ruta = new List<int>();
            while (!inversa.EstaVacia)
                ruta.Add(inversa.Desapilar());

            return new ResultadoRuta(ruta, distancia[destino]);
        }

        public bool Alcanzable(int origen, int destino) => RutaMinima(origen, destino) != null;

        // Red de ejemplo de la Caja Municipal. Los PESOS son ilustrativos (minutos de enlace);
        // reemplázalos por los valores medidos en tu observación de campo.
        public static Grafo CrearRedEjemplo()
        {
            Grafo g = new Grafo();
            int sede = g.AgregarVertice("Sede Arequipa");   // 0
            int cayma = g.AgregarVertice("Cayma");          // 1
            int yana = g.AgregarVertice("Yanahuara");       // 2
            int characato = g.AgregarVertice("Characato");  // 3
            int camana = g.AgregarVertice("Camaná");        // 4
            int mollendo = g.AgregarVertice("Mollendo");    // 5
            int chivay = g.AgregarVertice("Chivay");        // 6
            int cabana = g.AgregarVertice("Cabanaconde");   // 7
            int aplao = g.AgregarVertice("Aplao");          // 8

            g.AgregarArista(sede, cayma, 4);
            g.AgregarArista(sede, yana, 3);
            g.AgregarArista(cayma, yana, 2);
            g.AgregarArista(sede, characato, 12);
            g.AgregarArista(sede, camana, 60);
            g.AgregarArista(camana, mollendo, 45);
            g.AgregarArista(sede, mollendo, 70);
            g.AgregarArista(camana, aplao, 50);
            g.AgregarArista(sede, chivay, 90);
            g.AgregarArista(chivay, cabana, 40);
            return g;
        }

        private bool EsVertice(int v) => v >= 0 && v < nombres.Count;

        private Arista? BuscarArista(int desde, int hacia)
        {
            if (!EsVertice(desde) || !EsVertice(hacia)) return null;
            return adyacencia[desde].Buscar(a => a.Destino == hacia);
        }
    }
}
