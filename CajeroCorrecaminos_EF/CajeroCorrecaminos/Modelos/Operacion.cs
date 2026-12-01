namespace CajeroCorrecaminos.Modelos
{
    public enum TipoOperacion
    {
        Deposito,
        Retiro,
        Transferencia,
        Reversa,
        EliminacionBoleta,
        EliminacionBoletas
    }

    /// movimiento del cajero (depósito, retiro, transferencia o reversa).
    public class Operacion
    {
        public int Id { get; }

        /// Código de operación (clave de búsqueda del árbol BST). Es un número de 7 dígitos
        /// NO secuencial, como los códigos reales de una transferencia; derivado del Id de forma
        /// biyectiva (9 999 991 es primo), por lo que no hay colisiones para Id menor que 9 999 991.
        /// El multiplicador 6 180 341 (≈ 0.618 · 9 999 991, razón áurea) reparte los códigos de modo que
        /// el BST quede equilibrado (altura 14 con 1 000 nodos y 33 con 1 000 000); con un multiplicador
        /// pequeño (p. ej. 7919) los códigos llegarían en rachas ascendentes y el árbol degeneraría
        /// (altura ≈ 1 000 con 1 000 nodos).
        public int Codigo { get; }
        public string CodigoTexto => $"OP-{Codigo:0000000}";
        public TipoOperacion Tipo { get; }
        public string CuentaOrigen { get; }
        public string? CuentaDestino { get; }
        public decimal Monto { get; }
        public DateTime Fecha { get; }

        /// Si es una Reversa, Id de la operación original que se deshizo.
        public int? IdReferencia { get; }

        public bool Revertida { get; set; }

        public Operacion(int id, TipoOperacion tipo, string cuentaOrigen, string? cuentaDestino,
                         decimal monto, int? idReferencia = null)
        {
            Id = id;
            Codigo = CodigoDesdeId(id);
            Tipo = tipo;
            CuentaOrigen = cuentaOrigen;
            CuentaDestino = cuentaDestino;
            Monto = monto;
            IdReferencia = idReferencia;
            Fecha = DateTime.Now;
        }

        public const int ModuloCodigos = 9999991;

        public static int CodigoDesdeId(int id) => (int)(((long)id * 6180341L + 104729L) % ModuloCodigos);

        public override string ToString()
        {
            string nombre = Tipo switch
            {
                TipoOperacion.Deposito => "Depósito",
                TipoOperacion.Retiro => "Retiro",
                TipoOperacion.Transferencia => "Transferencia",
                TipoOperacion.Reversa => "Reversa",
                TipoOperacion.EliminacionBoleta => "Eliminación de boleta",
                _ => "Eliminación de boletas"
            };

            string texto = Tipo is TipoOperacion.EliminacionBoleta or TipoOperacion.EliminacionBoletas
                ? $"#{Id:000} {Fecha:HH:mm:ss}  {nombre}"
                : $"#{Id:000} {Fecha:HH:mm:ss}  {nombre}  S/ {Monto:0.00}";

            if (Tipo == TipoOperacion.Transferencia)
                texto += $"  ({CuentaOrigen} → {CuentaDestino})";
            else if (Tipo == TipoOperacion.Reversa)
                texto += $"  (anula #{IdReferencia:000})";
            else if (Tipo == TipoOperacion.EliminacionBoleta)
                texto += $"  (elimina #{IdReferencia:000})";
            else if (Tipo == TipoOperacion.EliminacionBoletas)
                texto += $"  ({Monto:0} boletas eliminadas)";

            if (Revertida) texto += "  [REVERTIDA]";
            return texto;
        }
    }
}
