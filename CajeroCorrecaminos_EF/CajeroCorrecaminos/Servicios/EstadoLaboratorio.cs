using CajeroCorrecaminos.Estructuras;

namespace CajeroCorrecaminos.Servicios
{
    /// Estado del laboratorio que debe SOBREVIVIR al cierre de la ventana: la red de agencias (grafo),
    /// el procesador de colas con sus turnos circulares y el número de la próxima solicitud.
    /// Lo crea Form1 una sola vez y se lo entrega a FormLaboratorio cada vez que se abre.
    public class EstadoLaboratorio
    {
        public const string Sede = "Sede Arequipa";

        public Grafo Grafo { get; } = Grafo.CrearRedEjemplo();
        public ProcesadorCola Procesador { get; }
        public int SiguienteSolicitud { get; set; } = 1;

        // Caché: qué agencias son alcanzables desde la sede. Se recalcula solo cuando cambia
        // Grafo.Version, así evitamos correr Dijkstra por cada solicitud de un pico de 200 000.
        private bool[] enLinea = Array.Empty<bool>();
        private int versionCache = -1;

        public EstadoLaboratorio(Banco banco)
        {
            Procesador = new ProcesadorCola(banco, AgenciaEnLinea);

            foreach (string nombre in Grafo.Nombres)
            {
                if (nombre != Sede) Procesador.Turnos.Agregar(nombre);
            }
        }

        /// Una agencia está en línea si la sede llega hasta ella por enlaces activos.
        public bool AgenciaEnLinea(string agencia)
        {
            if (agencia == Sede) return true;

            int indice = Grafo.IndiceDe(agencia);
            if (indice < 0) return false;

            if (versionCache != Grafo.Version) RecalcularCache();
            return enLinea[indice];
        }

        private void RecalcularCache()
        {
            int sede = Grafo.IndiceDe(Sede);
            enLinea = new bool[Grafo.CantidadVertices];

            for (int v = 0; v < enLinea.Length; v++)
                enLinea[v] = v == sede || Grafo.Alcanzable(sede, v);

            versionCache = Grafo.Version;
        }
    }
}
