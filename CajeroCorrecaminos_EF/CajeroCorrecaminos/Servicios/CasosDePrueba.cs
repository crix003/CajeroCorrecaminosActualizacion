using CajeroCorrecaminos.Estructuras;
using CajeroCorrecaminos.Modelos;

namespace CajeroCorrecaminos.Servicios
{
    public record ResultadoPrueba(string Id, string Modulo, string Descripcion,
                                  string Esperado, string Obtenido, bool Aprobada);

    /// Casos de prueba automáticos. Se ejecutan desde la pestaña "Casos de prueba" del
    /// Laboratorio y generan un registro con fecha y hora para adjuntar como evidencia.
    public static class CasosDePrueba
    {
        public static List<ResultadoPrueba> EjecutarTodos()
        {
            List<ResultadoPrueba> lista = new List<ResultadoPrueba>();

            void Caso(string id, string modulo, string descripcion, Func<(string esperado, string obtenido)> accion)
            {
                try
                {
                    (string esperado, string obtenido) = accion();
                    lista.Add(new ResultadoPrueba(id, modulo, descripcion, esperado, obtenido, esperado == obtenido));
                }
                catch (Exception ex)
                {
                    lista.Add(new ResultadoPrueba(id, modulo, descripcion, "sin excepción",
                        ex.GetType().Name + ": " + ex.Message, false));
                }
            }

            // ---------------- COLA ----------------
            Caso("C-01", "Cola", "Respeta el orden de llegada (FIFO)", () =>
            {
                Cola<int> c = new Cola<int>();
                for (int i = 1; i <= 5; i++) c.Encolar(i);
                List<int> salida = new List<int>();
                while (!c.EstaVacia) salida.Add(c.Desencolar());
                return ("1,2,3,4,5", string.Join(",", salida));
            });

            Caso("C-02", "Cola", "Desencolar una cola vacía lanza InvalidOperationException", () =>
            {
                Cola<int> c = new Cola<int>();
                return ("InvalidOperationException", Excepcion(() => c.Desencolar()));
            });

            Caso("C-03", "Cola", "Tras vaciarse, la cola vuelve a funcionar (punteros frente/final)", () =>
            {
                Cola<int> c = new Cola<int>();
                c.Encolar(1);
                c.Desencolar();
                c.Encolar(7);
                c.Encolar(8);
                return ("7,8|2", string.Join(",", c) + "|" + c.Cantidad);
            });

            Caso("C-04", "Cola", "Pico de 10 000 solicitudes: se atienden en orden de llegada", () =>
            {
                Banco banco = new Banco();
                ProcesadorCola proc = new ProcesadorCola(banco, _ => true);
                foreach (Solicitud s in GeneradorCarga.GenerarPico(10000,
                             new List<string> { "Sede Arequipa", "Cayma" },
                             new List<string> { "1001", "1002", "1003" }))
                    proc.Encolar(s);

                proc.ProcesarVarias(int.MaxValue);
                bool todas = proc.Atendidas + proc.Rechazadas == 10000;
                return ("violaciones=0;procesadas=10000", $"violaciones={proc.ViolacionesDeOrden};procesadas={(todas ? 10000 : proc.Atendidas + proc.Rechazadas)}");
            });

            Caso("C-05", "Cola", "El detector de orden FIFO sí detecta una solicitud atendida fuera de orden", () =>
            {
                Banco banco = new Banco();
                ProcesadorCola proc = new ProcesadorCola(banco, _ => true);
                proc.Encolar(new Solicitud(2, "Cayma", TipoOperacion.Deposito, "1001", null, 10m));
                proc.Encolar(new Solicitud(1, "Cayma", TipoOperacion.Deposito, "1001", null, 10m));
                proc.ProcesarVarias(10);
                return ("1", proc.ViolacionesDeOrden.ToString());
            });

            // ---------------- PILA ----------------
            Caso("P-01", "Pila", "Último en entrar, primero en salir (LIFO)", () =>
            {
                Pila<int> p = new Pila<int>();
                for (int i = 1; i <= 4; i++) p.Apilar(i);
                List<int> salida = new List<int>();
                while (!p.EstaVacia) salida.Add(p.Desapilar());
                return ("4,3,2,1", string.Join(",", salida));
            });

            Caso("P-02", "Pila", "Desapilar una pila vacía lanza InvalidOperationException", () =>
            {
                Pila<int> p = new Pila<int>();
                return ("InvalidOperationException", Excepcion(() => p.Desapilar()));
            });

            Caso("P-03", "Pila", "Revertir un depósito errado devuelve el saldo original", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1001")!;
                decimal antes = c.Saldo;
                b.Depositar(c, 250m);
                Resultado r = b.RevertirUltima(c);
                return ($"True|{antes}|True", $"{r.Exito}|{c.Saldo}|{c.HistorialReversas.Cantidad == 1}");
            });

            Caso("P-04", "Pila", "Revertir un retiro devuelve el dinero", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1001")!;
                decimal antes = c.Saldo;
                b.Retirar(c, 100m);
                b.RevertirUltima(c);
                return (antes.ToString(), c.Saldo.ToString());
            });

            Caso("P-05", "Pila", "Se revierte primero la última operación (orden inverso)", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1001")!;
                b.Depositar(c, 10m);   // #1
                b.Depositar(c, 20m);   // #2
                Resultado r = b.RevertirUltima(c);
                Operacion tope = c.PilaReversas.VerTope();
                return ("revierte #2; queda #1 en el tope", $"revierte #{(r.Mensaje.Contains("#002") ? 2 : 0)}; queda #{tope.Id} en el tope");
            });

            Caso("P-06", "Pila", "Revertir con la pila vacía devuelve error sin cambiar el saldo", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1002")!;
                decimal antes = c.Saldo;
                Resultado r = b.RevertirUltima(c);
                return ($"False|{antes}", $"{r.Exito}|{c.Saldo}");
            });

            Caso("P-07", "Pila", "Reversa de transferencia rechazada si el destino ya gastó el dinero; la pila no se altera", () =>
            {
                Banco b = new Banco();
                Cuenta origen = b.BuscarCuenta("1001")!;
                Cuenta destino = b.BuscarCuenta("1003")!;
                b.Transferir(origen, "1003", 100m);
                b.Retirar(destino, destino.Saldo);   // el destino se queda sin saldo
                Resultado r = b.RevertirUltima(origen);
                return ("False|1", $"{r.Exito}|{origen.PilaReversas.Cantidad}");
            });

            // ---------------- ÁRBOL BST ----------------
            Caso("B-01", "Árbol BST", "Insertar y buscar una clave existente", () =>
            {
                ArbolBST<string> a = new ArbolBST<string>();
                a.Insertar(50, "cincuenta");
                a.Insertar(30, "treinta");
                a.Insertar(70, "setenta");
                string? v = a.Buscar(30, out int comp);
                return ("treinta|2", $"{v}|{comp}");
            });

            Caso("B-02", "Árbol BST", "Buscar una clave inexistente devuelve null", () =>
            {
                ArbolBST<string> a = new ArbolBST<string>();
                a.Insertar(50, "x");
                string? v = a.Buscar(99, out _);
                return ("null", v ?? "null");
            });

            Caso("B-03", "Árbol BST", "No se aceptan claves duplicadas", () =>
            {
                ArbolBST<int> a = new ArbolBST<int>();
                bool primera = a.Insertar(5, 1);
                bool segunda = a.Insertar(5, 2);
                return ("True|False|1", $"{primera}|{segunda}|{a.Cantidad}");
            });

            Caso("B-04", "Árbol BST", "El recorrido en orden entrega las claves ordenadas", () =>
            {
                ArbolBST<int> a = new ArbolBST<int>();
                foreach (int k in new[] { 8, 3, 10, 1, 6, 14, 4, 7, 13 }) a.Insertar(k, k);
                string salida = string.Join(",", a.EnOrden().Select(p => p.Key));
                return ("1,3,4,6,7,8,10,13,14", salida);
            });

            Caso("B-05", "Árbol BST", "Altura: equilibrado = 3 niveles; claves ordenadas degeneran a n niveles", () =>
            {
                ArbolBST<int> equilibrado = new ArbolBST<int>();
                foreach (int k in new[] { 4, 2, 6, 1, 3, 5, 7 }) equilibrado.Insertar(k, k);

                ArbolBST<int> degenerado = new ArbolBST<int>();
                for (int k = 1; k <= 7; k++) degenerado.Insertar(k, k);

                return ("3|7", $"{equilibrado.Altura()}|{degenerado.Altura()}");
            });

            Caso("B-06", "Árbol BST", "Consulta por código: el árbol encuentra lo mismo que la lista con muchos menos pasos", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1001")!;
                for (int i = 0; i < 2000; i++) b.Depositar(c, 1m);

                int codigo = Operacion.CodigoDesdeId(1000);
                Operacion? porArbol = b.BuscarPorCodigo(codigo, out int cArbol);
                Operacion? porLista = b.BuscarPorCodigoLineal(codigo, out int cLista);

                bool mismo = porArbol != null && porLista != null && porArbol.Id == porLista.Id;
                bool menos = cArbol < cLista / 10;
                return ("True|True", $"{mismo}|{menos}");
            });

            Caso("B-07", "Árbol BST", "Cada operación del cajero queda indexada por su código", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1001")!;
                b.Depositar(c, 5m);
                b.Retirar(c, 2m);
                b.RevertirUltima(c);
                return ("3", b.Indice.Cantidad.ToString());
            });

            Caso("B-08", "Árbol BST", "La altura mantenida en Insertar coincide con la recalculada por niveles", () =>
            {
                ArbolBST<int> a = new ArbolBST<int>();
                for (int i = 1; i <= 1000; i++) a.Insertar(Operacion.CodigoDesdeId(i), i);

                ArbolBST<int> d = new ArbolBST<int>();
                for (int k = 1; k <= 50; k++) d.Insertar(k, k);

                return ("True|True|True",
                        $"{a.Altura() == a.AlturaPorNiveles()}|{d.Altura() == d.AlturaPorNiveles()}|{a.Altura() <= 20}");
            });

            // ---------------- LISTAS ----------------
            Caso("L-01", "Lista doble", "Insertar al inicio y al final; recorrido hacia adelante y hacia atrás", () =>
            {
                ListaEnlazada<int> l = new ListaEnlazada<int>();
                l.AgregarFinal(2);
                l.AgregarFinal(3);
                l.AgregarInicio(1);
                return ("1,2,3|3,2,1", string.Join(",", l) + "|" + string.Join(",", l.RecorrerInverso()));
            });

            Caso("L-02", "Lista doble", "Eliminar cabeza, medio y último reconecta los enlaces", () =>
            {
                ListaEnlazada<int> l = new ListaEnlazada<int>();
                for (int i = 1; i <= 5; i++) l.AgregarFinal(i);
                l.EliminarPrimero(x => x == 1);
                l.EliminarPrimero(x => x == 3);
                l.EliminarPrimero(x => x == 5);
                return ("2,4|4,2|2", string.Join(",", l) + "|" + string.Join(",", l.RecorrerInverso()) + "|" + l.Cantidad);
            });

            Caso("L-03", "Lista circular", "Tras n avances el cursor vuelve al primer elemento", () =>
            {
                ListaCircular<string> l = new ListaCircular<string>();
                l.Agregar("A");
                l.Agregar("B");
                l.Agregar("C");
                for (int i = 0; i < 3; i++) l.Avanzar();
                return ("A|3", l.Actual + "|" + l.Cantidad);
            });

            Caso("L-04", "Lista circular", "Los reintentos terminan: tras MaxIntentos la solicitud se rechaza (sin bucle infinito)", () =>
            {
                Banco banco = new Banco();
                ProcesadorCola proc = new ProcesadorCola(banco, _ => false);   // nadie tiene conexión
                proc.Turnos.Agregar("Cayma");
                proc.Encolar(new Solicitud(1, "Cayma", TipoOperacion.Deposito, "1001", null, 10m));
                proc.ProcesarSiguiente();   // pasa a reintentos

                int ticks = 0;
                while (!proc.Reintentos.EstaVacia && ticks < 100)
                {
                    proc.Tick();
                    ticks++;
                }
                return ($"vacía|rechazadas=1|ticks={ProcesadorCola.MaxIntentos}",
                        $"{(proc.Reintentos.EstaVacia ? "vacía" : "con datos")}|rechazadas={proc.Rechazadas}|ticks={ticks}");
            });

            Caso("L-05", "Cola + circular", "Al volver la conexión, la solicitud diferida se atiende", () =>
            {
                Banco banco = new Banco();
                bool conexion = false;
                ProcesadorCola proc = new ProcesadorCola(banco, _ => conexion);
                proc.Turnos.Agregar("Cayma");
                Cuenta c = banco.BuscarCuenta("1001")!;
                decimal antes = c.Saldo;

                proc.Encolar(new Solicitud(1, "Cayma", TipoOperacion.Deposito, "1001", null, 40m));
                proc.ProcesarSiguiente();          // sin conexión → diferida
                conexion = true;
                proc.Tick();                       // vuelve a la cola de entrada
                proc.ProcesarSiguiente();          // ahora sí
                return ($"{antes + 40m}|1", $"{c.Saldo}|{proc.Atendidas}");
            });

            // ---------------- GRAFO ----------------
            Caso("G-01", "Grafo", "Ruta mínima Sede → Mollendo = directa (costo 70)", () =>
            {
                Grafo g = Grafo.CrearRedEjemplo();
                ResultadoRuta? r = g.RutaMinima(g.IndiceDe("Sede Arequipa"), g.IndiceDe("Mollendo"));
                return ("Sede Arequipa > Mollendo|70", r == null ? "sin ruta" : NombreRuta(g, r) + "|" + r.Costo);
            });

            Caso("G-02", "Grafo", "Si el enlace directo cae, la ruta se recalcula por Camaná (costo 105)", () =>
            {
                Grafo g = Grafo.CrearRedEjemplo();
                int sede = g.IndiceDe("Sede Arequipa");
                int moll = g.IndiceDe("Mollendo");
                g.CambiarEstado(sede, moll, false);
                ResultadoRuta? r = g.RutaMinima(sede, moll);
                return ("Sede Arequipa > Camaná > Mollendo|105", r == null ? "sin ruta" : NombreRuta(g, r) + "|" + r.Costo);
            });

            Caso("G-03", "Grafo", "Agencia aislada (sin enlaces activos) no tiene ruta", () =>
            {
                Grafo g = Grafo.CrearRedEjemplo();
                int sede = g.IndiceDe("Sede Arequipa");
                g.CambiarEstado(sede, g.IndiceDe("Chivay"), false);
                ResultadoRuta? r = g.RutaMinima(sede, g.IndiceDe("Cabanaconde"));
                return ("sin ruta", r == null ? "sin ruta" : "hay ruta");
            });

            Caso("G-04", "Grafo", "Conexiones inválidas (mismo nodo, peso ≤ 0, repetida) se rechazan", () =>
            {
                Grafo g = new Grafo();
                int a = g.AgregarVertice("A");
                int b = g.AgregarVertice("B");
                bool ok = g.AgregarArista(a, b, 5);
                bool mismo = g.AgregarArista(a, a, 5);
                bool cero = g.AgregarArista(a, b, 0);
                bool repetida = g.AgregarArista(b, a, 7);
                return ("True|False|False|False", $"{ok}|{mismo}|{cero}|{repetida}");
            });

            // ---------------- BANCO ----------------
            Caso("K-01", "Banco", "Una transferencia conserva el dinero total del sistema", () =>
            {
                Banco b = new Banco();
                decimal total = 0;
                foreach (Cuenta c in b.Cuentas) total += c.Saldo;

                b.Transferir(b.BuscarCuenta("1001")!, "1002", 123.45m);

                decimal despues = 0;
                foreach (Cuenta c in b.Cuentas) despues += c.Saldo;
                return ("True", (total == despues).ToString());
            });

            Caso("K-02", "Banco", "Montos inválidos y saldo insuficiente se rechazan", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1003")!;
                bool cero = b.Retirar(c, 0m).Exito;
                bool negativo = b.Depositar(c, -5m).Exito;
                bool exceso = b.Retirar(c, c.Saldo + 1m).Exito;
                return ("False|False|False", $"{cero}|{negativo}|{exceso}");
            });

            Caso("K-03", "Banco", "Login correcto e incorrecto", () =>
            {
                Banco b = new Banco();
                bool bien = b.Login("1001", "1234") != null;
                bool mal = b.Login("1001", "0000") != null;
                return ("True|False", $"{bien}|{mal}");
            });

            // ---------------- TARJETA (cajero) ----------------
            Caso("T-01", "Tarjeta", "Tres PIN errados seguidos bloquean la tarjeta", () =>
            {
                Banco b = new Banco();
                for (int i = 0; i < Banco.MaxIntentosPin; i++) b.IniciarSesion("1001", "0000", out _);
                Cuenta c = b.BuscarCuenta("1001")!;
                return ("True|3", $"{c.Bloqueada}|{c.IntentosFallidos}");
            });

            Caso("T-02", "Tarjeta", "Un PIN correcto reinicia el contador de intentos", () =>
            {
                Banco b = new Banco();
                b.IniciarSesion("1001", "0000", out _);
                b.IniciarSesion("1001", "0000", out _);
                Resultado r = b.IniciarSesion("1001", "1234", out Cuenta? cuenta);
                Cuenta c = b.BuscarCuenta("1001")!;
                return ("True|0|False", $"{r.Exito && cuenta != null}|{c.IntentosFallidos}|{c.Bloqueada}");
            });

            Caso("T-03", "Tarjeta", "Una tarjeta bloqueada rechaza el PIN correcto; al desbloquearla vuelve a entrar", () =>
            {
                Banco b = new Banco();
                for (int i = 0; i < Banco.MaxIntentosPin; i++) b.Login("1001", "0000");
                bool conBloqueo = b.Login("1001", "1234") != null;
                b.Desbloquear(b.BuscarCuenta("1001")!);
                bool desbloqueada = b.Login("1001", "1234") != null;
                return ("False|True", $"{conBloqueo}|{desbloqueada}");
            });

            // ---------------- DISPENSADOR (retiro por billetes) ----------------
            Caso("D-01", "Dispensador", "370 se entrega con el voraz como 200 + 100 + 50 + 20", () =>
            {
                Dispensador d = new Dispensador();
                bool ok = d.CalcularEntrega(370m, out List<(int Denominacion, int Cantidad)> entrega);
                return ("1×S/200 + 1×S/100 + 1×S/50 + 1×S/20|True", Dispensador.Describir(entrega) + "|" + ok);
            });

            Caso("D-02", "Dispensador", "Se rechazan montos que no son múltiplo de 10 o que pasan el tope por retiro", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1001")!;
                bool noMultiplo = b.RetirarEnCajero(c, 55m).Exito;
                bool sobreTope = b.RetirarEnCajero(c, 600m).Exito;
                return ("False|False|1000", $"{noMultiplo}|{sobreTope}|{c.Saldo}");
            });

            Caso("D-03", "Dispensador", "Sin efectivo suficiente el cajero rechaza sin tocar el saldo ni registrar nada", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1001")!;
                b.Cajero.Vaciar();
                Resultado r = b.RetirarEnCajero(c, 100m);
                return ("False|1000|0", $"{r.Exito}|{c.Saldo}|{b.Indice.Cantidad}");
            });

            Caso("D-04", "Dispensador", "Atasco: se debita, falla la entrega y el reverso automático deja todo coherente", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1001")!;
                b.Cajero.Atascado = true;
                Resultado r = b.RetirarEnCajero(c, 200m);
                // saldo intacto, pila vacía, 2 operaciones indexadas (retiro + reversa) y el efectivo sin cambios
                return ("False|1000|0|2|6800",
                        $"{r.Exito}|{c.Saldo}|{c.PilaReversas.Cantidad}|{b.Indice.Cantidad}|{b.Cajero.EfectivoTotal}");
            });

            Caso("D-05", "Dispensador", "Un retiro exitoso descuenta el saldo y los billetes entregados", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1001")!;
                Resultado r = b.RetirarEnCajero(c, 370m);
                return ("True|630|6430", $"{r.Exito}|{c.Saldo}|{b.Cajero.EfectivoTotal}");
            });

            // ---------------- FILA DE CLIENTES (cola) ----------------
            Caso("Q-01", "Fila (cola)", "Los clientes se atienden en orden de llegada (FIFO)", () =>
            {
                FilaClientes fila = new FilaClientes();
                fila.Llegar("1001");
                fila.Llegar("1002");
                fila.Llegar("1003");
                List<int> salida = new List<int>();
                while (!fila.EstaVacia) salida.Add(fila.Terminar()!.Numero);
                return ("1,2,3", string.Join(",", salida));
            });

            Caso("Q-02", "Fila (cola)", "Al terminar un turno se llama automáticamente al siguiente", () =>
            {
                FilaClientes fila = new FilaClientes();
                fila.Llegar("1001");
                fila.Llegar("1002");
                int antes = fila.Actual!.Numero;
                fila.Terminar();
                return ("1|2|1|1", $"{antes}|{fila.Actual?.Numero}|{fila.Cantidad}|{fila.Atendidos}");
            });

            Caso("Q-03", "Fila (cola)", "Terminar con la fila vacía no lanza excepción y devuelve null", () =>
            {
                FilaClientes fila = new FilaClientes();
                TurnoCliente? t = null;
                string excepcion = Excepcion(() => t = fila.Terminar());
                return ("sin excepción|null", excepcion + "|" + (t == null ? "null" : "turno"));
            });

            Caso("Q-04", "Fila (cola)", "Las llegadas rotan entre las cuentas del banco", () =>
            {
                Banco b = new Banco();
                for (int i = 0; i < 4; i++) b.LlegaCliente();
                return ("1001,1002,1003,1001", string.Join(",", b.Fila.Turnos.Select(t => t.Cuenta)));
            });

            // ---------------- RED + COLAS (integración) ----------------
            Caso("R-01", "Red + colas", "Con el enlace a Chivay cortado la solicitud se difiere; al restaurarlo se atiende", () =>
            {
                Banco banco = new Banco();
                EstadoLaboratorio estado = new EstadoLaboratorio(banco);
                Cuenta c = banco.BuscarCuenta("1001")!;
                decimal antes = c.Saldo;

                int sede = estado.Grafo.IndiceDe(EstadoLaboratorio.Sede);
                int chivay = estado.Grafo.IndiceDe("Chivay");
                estado.Grafo.CambiarEstado(sede, chivay, false);

                estado.Procesador.Encolar(new Solicitud(1, "Chivay", TipoOperacion.Deposito, "1001", null, 10m));
                ResultadoProceso? primera = estado.Procesador.ProcesarSiguiente();    // sin enlace → diferida

                estado.Grafo.CambiarEstado(sede, chivay, true);                       // vuelve el enlace
                for (int i = 0; i < estado.Procesador.Turnos.Cantidad && !estado.Procesador.Reintentos.EstaVacia; i++)
                    estado.Procesador.Tick();                                         // turnos circulares hasta Chivay

                ResultadoProceso? segunda = estado.Procesador.ProcesarSiguiente();
                return ($"Diferida|Atendida|{antes + 10m}", $"{primera?.Estado}|{segunda?.Estado}|{c.Saldo}");
            });

            // ---------------- BANCO (índice) ----------------
            Caso("K-04", "Banco", "La eliminación de boletas queda en el historial y en el índice por código", () =>
            {
                Banco b = new Banco();
                Cuenta c = b.BuscarCuenta("1001")!;
                b.Depositar(c, 5m);
                Operacion eliminacion = b.RegistrarEliminacionBoletas(c, 1);
                Operacion? hallada = b.BuscarPorCodigo(eliminacion.Codigo, out _);
                return ("True|2|2", $"{hallada?.Id == eliminacion.Id}|{b.Historial.Cantidad}|{b.Indice.Cantidad}");
            });

            return lista;
        }

        private static string Excepcion(Action accion)
        {
            try
            {
                accion();
                return "sin excepción";
            }
            catch (Exception ex)
            {
                return ex.GetType().Name;
            }
        }

        private static string NombreRuta(Grafo g, ResultadoRuta r)
        {
            List<string> nombres = new List<string>();
            foreach (int v in r.Ruta) nombres.Add(g.Nombres[v]);
            return string.Join(" > ", nombres);
        }
    }
}
