using CajeroCorrecaminos.Estructuras;
using CajeroCorrecaminos.Modelos;

namespace CajeroCorrecaminos.Servicios
{
    public readonly record struct Resultado(bool Exito, string Mensaje);

    /// Lógica del cajero
    public class Banco
    {
        public ListaEnlazada<Cuenta> Cuentas { get; } = new ListaEnlazada<Cuenta>();
        public ListaEnlazada<Operacion> Historial { get; } = new ListaEnlazada<Operacion>();

        /// Índice de operaciones por código (Árbol Binario de Búsqueda).
        public ArbolBST<Operacion> Indice { get; } = new ArbolBST<Operacion>();

        /// PIN errados seguidos que bloquean la tarjeta.
        public const int MaxIntentosPin = 3;

        /// Máximo que entrega el cajero por retiro (múltiplos de S/ 10).
        public const decimal MaxRetiroCajero = 500m;

        /// Efectivo del cajero (casetes de billetes).
        public Dispensador Cajero { get; } = new Dispensador();

        /// Fila de clientes frente al cajero (Cola FIFO).
        public FilaClientes Fila { get; } = new FilaClientes();

        private int siguienteId = 1;
        private int llegadas;

        public Banco()
        {
            // Cuentas de prueba
            Cuentas.AgregarFinal(new Cuenta("1001", "Cliente Uno", "1234", 1000m));
            Cuentas.AgregarFinal(new Cuenta("1002", "Cliente Dos", "1111", 500m));
            Cuentas.AgregarFinal(new Cuenta("1003", "Cliente Tres", "2222", 300m));
        }

        // Toda operación se guarda en el historial (lista) Y en el índice (árbol).
        private void Registrar(Operacion op)
        {
            Historial.AgregarInicio(op);

            // Si el código ya existía el índice quedaría incompleto sin que nadie lo note: se avisa.
            if (!Indice.Insertar(op.Codigo, op))
                throw new InvalidOperationException(
                    $"Código de operación repetido ({op.CodigoTexto}): se agotó el espacio de códigos.");
        }

        /// Consulta por código usando el árbol (no recorre todo el registro).
        public Operacion? BuscarPorCodigo(int codigo, out int comparaciones) =>
            Indice.Buscar(codigo, out comparaciones);

        /// Misma consulta con recorrido lineal de la lista (solo para comparar costos).
        public Operacion? BuscarPorCodigoLineal(int codigo, out int comparaciones) =>
            Historial.BuscarConConteo(o => o.Codigo == codigo, out comparaciones);

        public Cuenta? BuscarCuenta(string numero) =>
            Cuentas.Buscar(c => c.Numero == numero);

        public Cuenta? Login(string numero, string pin)
        {
            IniciarSesion(numero, pin, out Cuenta? cuenta);
            return cuenta;
        }

        /// Inicio de sesión con control de intentos: 3 PIN errados seguidos bloquean la tarjeta, y una
        /// tarjeta bloqueada rechaza incluso el PIN correcto. 'cuenta' es null si no se pudo entrar.
        public Resultado IniciarSesion(string numero, string pin, out Cuenta? cuenta)
        {
            cuenta = null;
            Cuenta? candidata = BuscarCuenta(numero);

            if (candidata == null)
                return new Resultado(false, "Cuenta o PIN incorrectos.");
            if (candidata.Bloqueada)
                return new Resultado(false, "Tarjeta bloqueada.");

            if (candidata.Pin == pin)
            {
                candidata.IntentosFallidos = 0;
                cuenta = candidata;
                return new Resultado(true, "");
            }

            candidata.IntentosFallidos++;
            if (candidata.IntentosFallidos >= MaxIntentosPin)
            {
                candidata.Bloqueada = true;
                return new Resultado(false, "PIN incorrecto. Tarjeta bloqueada.");
            }

            int quedan = MaxIntentosPin - candidata.IntentosFallidos;
            return new Resultado(false, $"PIN incorrecto (quedan {quedan}).");
        }

        public void Desbloquear(Cuenta cuenta)
        {
            cuenta.Bloqueada = false;
            cuenta.IntentosFallidos = 0;
        }

        /// Llega un cliente a la fila. Cada llegada trae la tarjeta de una cuenta distinta, rotando
        /// entre las cuentas no bloqueadas (si todas están bloqueadas, entre todas).
        public TurnoCliente LlegaCliente()
        {
            List<string> numeros = new List<string>();
            foreach (Cuenta c in Cuentas)
            {
                if (!c.Bloqueada) numeros.Add(c.Numero);
            }
            if (numeros.Count == 0)
            {
                foreach (Cuenta c in Cuentas) numeros.Add(c.Numero);
            }

            string numero = numeros[llegadas % numeros.Count];
            llegadas++;
            return Fila.Llegar(numero);
        }

        // ---------------- DEPÓSITO ----------------
        public Resultado Depositar(Cuenta cuenta, decimal monto)
        {
            if (monto <= 0)
                return new Resultado(false, "El monto debe ser mayor a 0.");

            cuenta.Saldo += monto;

            Operacion op = new Operacion(siguienteId++, TipoOperacion.Deposito, cuenta.Numero, null, monto);
            Registrar(op);
            cuenta.PilaReversas.Apilar(op);
            cuenta.HistorialPila.AgregarFinal(op);

            return new Resultado(true, $"Depósito de S/ {monto:0.00} realizado (operación #{op.Id:000}).");
        }

        // ---------------- RETIRO ----------------
        public Resultado Retirar(Cuenta cuenta, decimal monto)
        {
            if (monto <= 0)
                return new Resultado(false, "El monto debe ser mayor a 0.");
            if (monto > cuenta.Saldo)
                return new Resultado(false, "Saldo insuficiente.");

            cuenta.Saldo -= monto;

            Operacion op = new Operacion(siguienteId++, TipoOperacion.Retiro, cuenta.Numero, null, monto);
            Registrar(op);
            cuenta.PilaReversas.Apilar(op);
            cuenta.HistorialPila.AgregarFinal(op);

            return new Resultado(true, $"Retiro de S/ {monto:0.00} realizado (operación #{op.Id:000}).");
        }

        // ---------------- RETIRO EN EL CAJERO (con billetes) ----------------
        // Flujo de un cajero real: valida, DEBITA la cuenta, intenta entregar los billetes y, si el
        // dispensador falla, hace el REVERSO AUTOMÁTICO usando la misma pila de reversas.
        // Retirar() sigue siendo el movimiento contable (lo usa también la cola de solicitudes).
        public Resultado RetirarEnCajero(Cuenta cuenta, decimal monto)
        {
            if (monto <= 0)
                return new Resultado(false, "El monto debe ser mayor a 0.");
            if (monto % Dispensador.DenominacionMinima != 0)
                return new Resultado(false, $"El cajero solo entrega múltiplos de S/ {Dispensador.DenominacionMinima}.");
            if (monto > MaxRetiroCajero)
                return new Resultado(false, $"El máximo por retiro es S/ {MaxRetiroCajero:0}.");
            if (monto > cuenta.Saldo)
                return new Resultado(false, "Saldo insuficiente.");
            if (!Cajero.CalcularEntrega(monto, out _))
                return new Resultado(false, "El cajero no tiene billetes suficientes para ese monto.");

            Resultado retiro = Retirar(cuenta, monto);
            if (!retiro.Exito) return retiro;

            Operacion op = cuenta.PilaReversas.VerTope();   // el retiro que se acaba de apilar

            if (!Cajero.Dispensar(monto, out List<(int Denominacion, int Cantidad)> entrega))
            {
                RevertirUltima(cuenta);                     // reverso automático
                return new Resultado(false,
                    $"Falla del dispensador: no se entregó el efectivo y se revirtió el retiro #{op.Id:000}. " +
                    $"Tu saldo sigue en S/ {cuenta.Saldo:0.00}.");
            }

            return new Resultado(true,
                $"Retiro de S/ {monto:0.00} realizado (operación #{op.Id:000}). " +
                $"Entrega: {Dispensador.Describir(entrega)}. Efectivo del cajero: S/ {Cajero.EfectivoTotal:N0}.");
        }

        // ---------------- TRANSFERENCIA ----------------
        public Resultado Transferir(Cuenta origen, string numeroDestino, decimal monto)
        {
            if (monto <= 0)
                return new Resultado(false, "El monto debe ser mayor a 0.");

            Cuenta? destino = BuscarCuenta(numeroDestino);
            if (destino == null)
                return new Resultado(false, "La cuenta destino no existe.");
            if (destino.Numero == origen.Numero)
                return new Resultado(false, "No puedes transferirte a tu misma cuenta.");
            if (monto > origen.Saldo)
                return new Resultado(false, "Saldo insuficiente.");

            origen.Saldo -= monto;
            destino.Saldo += monto;

            Operacion op = new Operacion(siguienteId++, TipoOperacion.Transferencia,
                                         origen.Numero, destino.Numero, monto);
            Registrar(op);
            origen.PilaReversas.Apilar(op);
            origen.HistorialPila.AgregarFinal(op);

            return new Resultado(true,
                $"Transferencia de S/ {monto:0.00} a la cuenta {destino.Numero} (operación #{op.Id:000}).");
        }

        // ---------------- REVERTIR ----------------

        public Resultado RevertirUltima(Cuenta cuenta)
        {
            if (cuenta.PilaReversas.EstaVacia)
                return new Resultado(false, "No hay operaciones para revertir.");

            Operacion op = cuenta.PilaReversas.VerTope();   // PEEK: se valida antes de sacarla

            string? destinoReversa = null;

            if (op.Tipo == TipoOperacion.Deposito)
            {
                if (cuenta.Saldo < op.Monto)
                    return new Resultado(false, "No se puede revertir el depósito: saldo insuficiente.");

                cuenta.Saldo -= op.Monto;
            }
            else if (op.Tipo == TipoOperacion.Retiro)
            {
                cuenta.Saldo += op.Monto;
            }
            else // Transferencia
            {
                Cuenta? destino = BuscarCuenta(op.CuentaDestino ?? "");
                if (destino == null)
                    return new Resultado(false, "La cuenta destino ya no existe.");
                if (destino.Saldo < op.Monto)
                    return new Resultado(false,
                        "No se puede revertir: la cuenta destino ya no tiene saldo suficiente.");

                destino.Saldo -= op.Monto;
                cuenta.Saldo += op.Monto;
                destinoReversa = destino.Numero;
            }

            cuenta.PilaReversas.Desapilar();                // POP
            op.Revertida = true;

            Operacion reversa = new Operacion(siguienteId++, TipoOperacion.Reversa,
                                              cuenta.Numero, destinoReversa, op.Monto, op.Id);
            Registrar(reversa);
            cuenta.HistorialReversas.Apilar(reversa);
            cuenta.HistorialPila.AgregarFinal(reversa);

            return new Resultado(true, $"Se revirtió la operación #{op.Id:000} (S/ {op.Monto:0.00}).");
        }

        /// Movimientos donde participa la cuenta
        public IEnumerable<Operacion> HistorialDe(Cuenta cuenta)
        {
            foreach (Operacion op in Historial)
            {
                if (op.CuentaOrigen == cuenta.Numero || op.CuentaDestino == cuenta.Numero)
                    yield return op;
            }
        }

        // Estas tres operaciones también se guardan en el historial y en el índice (árbol):
        // así toda boleta emitida se puede consultar luego por su código.
        public Operacion RegistrarReversa(Cuenta cuenta, Operacion operacionOriginal)
        {
            Operacion op = new Operacion(
                siguienteId++,
                TipoOperacion.Reversa,
                cuenta.Numero,
                operacionOriginal.CuentaDestino,
                operacionOriginal.Monto,
                operacionOriginal.Id);
            Registrar(op);
            return op;
        }

        public Operacion RegistrarEliminacionBoleta(Cuenta cuenta, Operacion boleta)
        {
            Operacion op = new Operacion(
                siguienteId++,
                TipoOperacion.EliminacionBoleta,
                cuenta.Numero,
                boleta.CuentaDestino,
                boleta.Monto,
                boleta.Id);
            Registrar(op);
            return op;
        }

        public Operacion RegistrarEliminacionBoletas(Cuenta cuenta, int cantidad)
        {
            Operacion op = new Operacion(
                siguienteId++,
                TipoOperacion.EliminacionBoletas,
                cuenta.Numero,
                null,
                cantidad);
            Registrar(op);
            return op;
        }
    }
}
