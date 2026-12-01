using CajeroCorrecaminos.Estructuras;

namespace CajeroCorrecaminos.Servicios
{
    /// Cliente que espera su turno frente al cajero. Lleva la tarjeta (cuenta) con la que va a operar.
    public class TurnoCliente
    {
        public int Numero { get; }
        public string Cuenta { get; }
        public DateTime Llegada { get; } = DateTime.Now;

        public string Texto => $"T-{Numero:000}";

        public TurnoCliente(int numero, string cuenta)
        {
            Numero = numero;
            Cuenta = cuenta;
        }
    }

    /// Fila de clientes frente al cajero: una Cola FIFO. El que está al frente es el turno que se
    /// está atendiendo; al terminar su sesión sale de la fila y se llama automáticamente al siguiente.
    public class FilaClientes
    {
        private readonly Cola<TurnoCliente> cola = new Cola<TurnoCliente>();
        private int siguienteNumero = 1;

        /// Clientes en la fila, incluido el que está siendo atendido.
        public int Cantidad => cola.Cantidad;

        public bool EstaVacia => cola.EstaVacia;

        /// Clientes ya atendidos (que terminaron su turno).
        public int Atendidos { get; private set; }

        /// Turno que se está atendiendo (el frente de la cola); null si no hay nadie.
        public TurnoCliente? Actual => cola.EstaVacia ? null : cola.VerFrente();

        /// Recorre la fila desde el frente hasta el final.
        public IEnumerable<TurnoCliente> Turnos => cola;

        /// Un cliente llega al final de la fila.
        public TurnoCliente Llegar(string cuenta)
        {
            TurnoCliente turno = new TurnoCliente(siguienteNumero++, cuenta);
            cola.Encolar(turno);
            return turno;
        }

        /// El cliente actual termina (o su tarjeta queda retenida): sale de la fila y el siguiente pasa
        /// a ser el turno actual. Devuelve null, sin lanzar excepción, si la fila estaba vacía.
        public TurnoCliente? Terminar()
        {
            if (cola.EstaVacia) return null;

            Atendidos++;
            return cola.Desencolar();
        }
    }
}
