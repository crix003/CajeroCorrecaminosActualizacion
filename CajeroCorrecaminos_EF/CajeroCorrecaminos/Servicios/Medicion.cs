using System.Diagnostics;
using CajeroCorrecaminos.Estructuras;
using CajeroCorrecaminos.Modelos;

namespace CajeroCorrecaminos.Servicios
{
    public record MedicionInsercion(int N, long DesplazamientosArreglo, long MsArreglo, long MsCola);

    public record MedicionBusqueda(int N, int Consultas, double PromLineal, double PromArbol,
                                   int AlturaArbol, double Log2N, long MsLineal, long MsArbol,
                                   int AlturaPeorCaso, double PromPeorCaso);

    /// Mediciones para justificar cada estructura frente a la alternativa estática.
    /// Los conteos (desplazamientos, comparaciones, altura) son DETERMINISTAS: salen igual en
    /// cada corrida y en cada computadora. Solo los milisegundos dependen del equipo.
    public static class Medicion
    {
        // Claves "tipo código de operación": distintas y sin orden aparente.
        private static int Clave(int i) => Operacion.CodigoDesdeId(i + 1);

        /// Alternativa estática (la del caso): arreglo que se mantiene ORDENADO y se reordena
        /// (desplazando elementos) en cada inserción, frente a encolar en una cola enlazada.
        public static MedicionInsercion MedirInsercion(int n)
        {
            int[] arreglo = new int[n];
            int cantidad = 0;
            long desplazamientos = 0;

            Stopwatch reloj = Stopwatch.StartNew();
            for (int i = 0; i < n; i++)
            {
                int clave = Clave(i);
                int pos = Array.BinarySearch(arreglo, 0, cantidad, clave);
                if (pos < 0) pos = ~pos;

                int aMover = cantidad - pos;
                if (aMover > 0) Array.Copy(arreglo, pos, arreglo, pos + 1, aMover);
                desplazamientos += aMover;

                arreglo[pos] = clave;
                cantidad++;
            }
            reloj.Stop();
            long msArreglo = reloj.ElapsedMilliseconds;

            Cola<int> cola = new Cola<int>();
            reloj.Restart();
            for (int i = 0; i < n; i++)
                cola.Encolar(Clave(i));
            reloj.Stop();

            return new MedicionInsercion(n, desplazamientos, msArreglo, reloj.ElapsedMilliseconds);
        }

        /// Búsqueda por código: recorrido lineal de la lista vs. árbol BST.
        /// Se comparan 'consultas' búsquedas de claves existentes, repartidas uniformemente.
        public static MedicionBusqueda MedirBusqueda(int n, int consultas)
        {
            ListaEnlazada<Operacion> lista = new ListaEnlazada<Operacion>();
            ArbolBST<Operacion> arbol = new ArbolBST<Operacion>();

            for (int i = 0; i < n; i++)
            {
                Operacion op = new Operacion(i + 1, TipoOperacion.Deposito, "1001", null, 1m);
                lista.AgregarFinal(op);
                arbol.Insertar(op.Codigo, op);
            }

            int paso = Math.Max(1, n / consultas);
            long totalLineal = 0, totalArbol = 0;
            int hechas = 0;

            Stopwatch reloj = Stopwatch.StartNew();
            for (int i = 0; i < n && hechas < consultas; i += paso, hechas++)
            {
                int codigo = Clave(i);
                lista.BuscarConConteo(o => o.Codigo == codigo, out int c);
                totalLineal += c;
            }
            reloj.Stop();
            long msLineal = reloj.ElapsedMilliseconds;

            hechas = 0;
            reloj.Restart();
            for (int i = 0; i < n && hechas < consultas; i += paso, hechas++)
            {
                arbol.Buscar(Clave(i), out int c);
                totalArbol += c;
            }
            reloj.Stop();
            long msArbol = reloj.ElapsedMilliseconds;

            // Peor caso del BST: claves que llegan ya ordenadas (el árbol degenera en una lista).
            // Se limita a 20 000 nodos para que la medición sea rápida.
            int m = Math.Min(n, 20000);
            ArbolBST<int> degenerado = new ArbolBST<int>();
            for (int i = 0; i < m; i++) degenerado.Insertar(i, i);

            long totalPeor = 0;
            int pasoPeor = Math.Max(1, m / consultas);
            int hechasPeor = 0;
            for (int i = 0; i < m && hechasPeor < consultas; i += pasoPeor, hechasPeor++)
            {
                degenerado.Buscar(i, out int c);
                totalPeor += c;
            }

            return new MedicionBusqueda(
                n, hechas,
                (double)totalLineal / hechas,
                (double)totalArbol / hechas,
                arbol.Altura(),
                Math.Log2(n),
                msLineal, msArbol,
                degenerado.Altura(),
                (double)totalPeor / hechasPeor);
        }
    }
}
