using CajeroCorrecaminos.Estructuras;
using CajeroCorrecaminos.Modelos;

namespace CajeroCorrecaminos.Servicios
{
    /// Solicitud que llega desde una agencia (billetera móvil) y espera su turno.
    public class Solicitud
    {
        public int Numero { get; }
        public string Agencia { get; }
        public TipoOperacion Tipo { get; }
        public string CuentaOrigen { get; }
        public string? CuentaDestino { get; }
        public decimal Monto { get; }
        public DateTime Llegada { get; } = DateTime.Now;

        /// Veces que se intentó atender con la agencia sin conexión.
        public int Intentos { get; set; }

        /// true si alguna vez pasó por la cola de reintentos (su regreso rompe el orden original a propósito).
        public bool Diferida { get; set; }

        public Solicitud(int numero, string agencia, TipoOperacion tipo, string cuentaOrigen,
                         string? cuentaDestino, decimal monto)
        {
            Numero = numero;
            Agencia = agencia;
            Tipo = tipo;
            CuentaOrigen = cuentaOrigen;
            CuentaDestino = cuentaDestino;
            Monto = monto;
        }

        public override string ToString()
        {
            string destino = CuentaDestino != null ? $" → {CuentaDestino}" : "";
            return $"S{Numero:00000} [{Agencia}] {Tipo} S/ {Monto:0.00} ({CuentaOrigen}{destino})";
        }
    }

    public enum EstadoProceso
    {
        Atendida,
        Rechazada,
        Diferida
    }

    public record ResultadoProceso(Solicitud Solicitud, EstadoProceso Estado, string Mensaje);

    /// Cola de llegada + cola de reintentos + turnos circulares.
    ///  - Entrada (Cola FIFO): respeta el orden de arribo de las transacciones.
    ///  - Reintentos (Cola FIFO): solicitudes de agencias sin conexión, a la espera.
    ///  - Turnos (Lista circular): el temporizador visita las agencias una tras otra; con
    ///    MaxIntentos se evita reintentar eternamente.
    public class ProcesadorCola
    {
        public const int MaxIntentos = 3;

        private readonly Banco banco;
        private readonly Func<string, bool> agenciaEnLinea;

        public Cola<Solicitud> Entrada { get; } = new Cola<Solicitud>();
        public Cola<Solicitud> Reintentos { get; } = new Cola<Solicitud>();
        public ListaCircular<string> Turnos { get; } = new ListaCircular<string>();

        public int Atendidas { get; private set; }
        public int Rechazadas { get; private set; }
        public int Diferidas { get; private set; }

        /// Número de la última solicitud atendida (sirve para comprobar el orden FIFO).
        public int UltimoNumeroAtendido { get; private set; }

        /// Cuántas veces se atendió (sin haber sido diferida) una solicitud con número MENOR al de la anterior (debe ser 0).
        public int ViolacionesDeOrden { get; private set; }

        public ProcesadorCola(Banco banco, Func<string, bool> agenciaEnLinea)
        {
            this.banco = banco;
            this.agenciaEnLinea = agenciaEnLinea;
        }

        public void Encolar(Solicitud solicitud) => Entrada.Encolar(solicitud);

        /// Atiende la solicitud del frente. Devuelve null si no hay nada que atender.
        public ResultadoProceso? ProcesarSiguiente()
        {
            if (Entrada.EstaVacia) return null;

            Solicitud s = Entrada.Desencolar();

            // Agencia sin conexión: no se pierde, pasa a la cola de reintentos.
            if (!agenciaEnLinea(s.Agencia))
            {
                s.Diferida = true;
                Reintentos.Encolar(s);
                Diferidas++;
                return new ResultadoProceso(s, EstadoProceso.Diferida,
                    $"{s} → agencia sin conexión, en cola de reintentos.");
            }

            if (!s.Diferida)
            {
                if (s.Numero < UltimoNumeroAtendido) ViolacionesDeOrden++;
                UltimoNumeroAtendido = s.Numero;
            }

            Resultado r = Ejecutar(s);
            if (r.Exito)
            {
                Atendidas++;
                return new ResultadoProceso(s, EstadoProceso.Atendida, r.Mensaje);
            }

            Rechazadas++;
            return new ResultadoProceso(s, EstadoProceso.Rechazada, $"{s} → {r.Mensaje}");
        }

        /// Atiende hasta 'limite' solicitudes (cota explícita: nunca queda en bucle infinito).
        public int ProcesarVarias(int limite)
        {
            int hechas = 0;
            while (hechas < limite && ProcesarSiguiente() != null)
                hechas++;
            return hechas;
        }

        /// Un "tick" del temporizador: avanza al siguiente turno circular. Si esa agencia ya tiene
        /// conexión, sus solicitudes pendientes vuelven al final de la cola de entrada; si no,
        /// cada una suma un intento y, al superar MaxIntentos, se rechaza definitivamente.
        public string Tick()
        {
            if (Turnos.EstaVacia) return "No hay agencias en el temporizador.";

            string agencia = Turnos.Avanzar();
            bool enLinea = agenciaEnLinea(agencia);
            int reencoladas = 0;
            int descartadas = 0;

            // Se da exactamente una vuelta a la cola de reintentos (cantidad fija al empezar).
            int pendientes = Reintentos.Cantidad;
            for (int i = 0; i < pendientes; i++)
            {
                Solicitud s = Reintentos.Desencolar();

                if (s.Agencia != agencia)
                {
                    Reintentos.Encolar(s);          // no es el turno de esta agencia: conserva su lugar
                }
                else if (enLinea)
                {
                    Entrada.Encolar(s);
                    reencoladas++;
                }
                else
                {
                    s.Intentos++;
                    if (s.Intentos >= MaxIntentos)
                    {
                        Rechazadas++;
                        descartadas++;
                    }
                    else
                    {
                        Reintentos.Encolar(s);
                    }
                }
            }

            string estado = enLinea ? "en línea" : "SIN conexión";
            return $"Turno de {agencia} ({estado}): {reencoladas} reencolada(s), {descartadas} rechazada(s) por agotar {MaxIntentos} intentos.";
        }

        private Resultado Ejecutar(Solicitud s)
        {
            Cuenta? origen = banco.BuscarCuenta(s.CuentaOrigen);
            if (origen == null) return new Resultado(false, "La cuenta origen no existe.");

            return s.Tipo switch
            {
                TipoOperacion.Deposito => banco.Depositar(origen, s.Monto),
                TipoOperacion.Retiro => banco.Retirar(origen, s.Monto),
                TipoOperacion.Transferencia => banco.Transferir(origen, s.CuentaDestino ?? "", s.Monto),
                _ => new Resultado(false, "Tipo de operación no permitido en la cola.")
            };
        }
    }

    /// Generador de picos de llegada REPRODUCIBLES (semilla fija): mismos datos en cada corrida,
    /// lo que permite repetir y comparar las pruebas.
    public static class GeneradorCarga
    {
        public static List<Solicitud> GenerarPico(int cantidad, IReadOnlyList<string> agencias,
                                                 IReadOnlyList<string> cuentas, int semilla = 2026, int primerNumero = 1)
        {
            Random azar = new Random(semilla);
            List<Solicitud> lista = new List<Solicitud>(cantidad);

            for (int i = 0; i < cantidad; i++)
            {
                string agencia = agencias[azar.Next(agencias.Count)];
                string origen = cuentas[azar.Next(cuentas.Count)];
                decimal monto = azar.Next(5, 51);

                int sorteo = azar.Next(100);
                if (sorteo < 50)
                {
                    string destino = origen;
                    while (destino == origen) destino = cuentas[azar.Next(cuentas.Count)];
                    lista.Add(new Solicitud(primerNumero + i, agencia, TipoOperacion.Transferencia, origen, destino, monto));
                }
                else if (sorteo < 80)
                {
                    lista.Add(new Solicitud(primerNumero + i, agencia, TipoOperacion.Deposito, origen, null, monto));
                }
                else
                {
                    lista.Add(new Solicitud(primerNumero + i, agencia, TipoOperacion.Retiro, origen, null, monto));
                }
            }

            return lista;
        }
    }
}
