# Cajero Correcaminos – Evaluación final de Estructuras de Datos (CIIN1190P)

Prototipo en C# (.NET 8, Windows Forms) del rediseño transaccional de una billetera móvil.

## Cómo ejecutar
1. Abrir `CajeroCorrecaminos.sln` en Visual Studio 2022 o posterior (carga de trabajo "Desarrollo de escritorio .NET").
2. Ejecutar (F5). Cuentas de prueba: 1001/1234, 1002/1111, 1003/2222.
3. Botón **Laboratorio de estructuras** (pantalla de login y cabecera del cajero).

## Estructuras (carpeta Estructuras)
| Estructura | Archivo | Uso |
|---|---|---|
| Cola FIFO | Cola.cs | Llegada de transacciones y reintentos |
| Pila LIFO | Pila.cs | Revertir el último abono |
| Lista doble | ListaEnlazada.cs | Historial de operaciones |
| Lista circular | ListaCircular.cs | Turnos del temporizador de reintentos |
| Árbol BST | ArbolBST.cs | Índice de operaciones por código |
| Grafo + Dijkstra | Grafo.cs | Rutas de sincronización entre agencias |

## Servicios
Banco (lógica), ProcesadorCola (cola + reintentos), GeneradorCarga (picos con semilla 2026), Medicion (estática vs dinámica), CasosDePrueba (30 casos).

## Evidencias a generar (con fecha)
- Pestaña **Casos de prueba** → Ejecutar → Guardar registro (.txt en Documentos) + captura.
- Pestaña **Rendimiento** → captura (los conteos son deterministas).
- Capturas de cola, árbol y grafo.
