using CajeroCorrecaminos.Estructuras;

namespace CajeroCorrecaminos.Modelos
{
    /// Casete (bandeja) de billetes de una misma denominación.
    public class Casete
    {
        public int Denominacion { get; }

        /// Billetes con los que se cargó el casete (sirve para dibujar la barra de efectivo).
        public int Capacidad { get; }

        public int Billetes { get; set; }

        public Casete(int denominacion, int billetes)
        {
            Denominacion = denominacion;
            Capacidad = billetes;
            Billetes = billetes;
        }
    }

    /// Dispensador de efectivo del cajero: casetes de billetes guardados en una lista enlazada,
    /// de la denominación MAYOR a la menor. La entrega se calcula con un algoritmo voraz:
    /// se toman todos los billetes posibles de la denominación más alta y se sigue con la siguiente.
    /// Limitación conocida (la tienen los dispensadores simples): con stock limitado, el voraz puede
    /// rechazar un monto que otra combinación sí cubriría (p. ej. 60 sin billetes de 10 pero con 20).
    public class Dispensador
    {
        public const int DenominacionMinima = 10;

        // Denominaciones (de mayor a menor) y billetes iniciales: 10×200 + 20×100 + 30×50 + 40×20 + 50×10 = S/ 6 800.
        private static readonly int[] Denominaciones = { 200, 100, 50, 20, 10 };
        private static readonly int[] BilletesIniciales = { 10, 20, 30, 40, 50 };

        private readonly ListaEnlazada<Casete> casetes = new ListaEnlazada<Casete>();

        /// Simula una falla mecánica: si es true, no entrega billetes (se usa para demostrar el reverso automático).
        public bool Atascado { get; set; }

        public IEnumerable<Casete> Casetes => casetes;

        public int EfectivoTotal
        {
            get
            {
                int total = 0;
                foreach (Casete c in casetes) total += c.Denominacion * c.Billetes;
                return total;
            }
        }

        public Dispensador()
        {
            Recargar();
        }

        /// Vuelve a cargar todos los casetes con su stock inicial.
        public void Recargar()
        {
            casetes.Limpiar();
            for (int i = 0; i < Denominaciones.Length; i++)
                casetes.AgregarFinal(new Casete(Denominaciones[i], BilletesIniciales[i]));
        }

        /// Deja todos los casetes en cero (para probar el rechazo por falta de efectivo).
        public void Vaciar()
        {
            foreach (Casete c in casetes) c.Billetes = 0;
        }

        /// Calcula (sin retirar nada) cómo se entregaría 'monto'. Devuelve false si no se puede.
        public bool CalcularEntrega(decimal monto, out List<(int Denominacion, int Cantidad)> entrega)
        {
            entrega = new List<(int Denominacion, int Cantidad)>();

            if (monto <= 0 || monto % DenominacionMinima != 0 || monto > EfectivoTotal)
                return false;

            int restante = (int)monto;
            foreach (Casete c in casetes)
            {
                int cantidad = Math.Min(restante / c.Denominacion, c.Billetes);
                if (cantidad > 0)
                {
                    entrega.Add((c.Denominacion, cantidad));
                    restante -= cantidad * c.Denominacion;
                }
            }

            return restante == 0;
        }

        /// Entrega 'monto' y descuenta los billetes. Devuelve false (sin tocar el stock) si está
        /// atascado o no hay combinación posible.
        public bool Dispensar(decimal monto, out List<(int Denominacion, int Cantidad)> entrega)
        {
            if (Atascado)
            {
                entrega = new List<(int Denominacion, int Cantidad)>();
                return false;
            }

            if (!CalcularEntrega(monto, out entrega)) return false;

            foreach ((int denominacion, int cantidad) in entrega)
            {
                Casete? casete = casetes.Buscar(c => c.Denominacion == denominacion);
                if (casete != null) casete.Billetes -= cantidad;
            }

            return true;
        }

        public static string Describir(List<(int Denominacion, int Cantidad)> entrega)
        {
            List<string> partes = new List<string>();
            foreach ((int denominacion, int cantidad) in entrega)
                partes.Add($"{cantidad}×S/{denominacion}");
            return string.Join(" + ", partes);
        }
    }
}
