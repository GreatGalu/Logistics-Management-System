using Logistics_Management_System.Algorithms;
using Logistics_Management_System.DataStructures;
using Logistics_Management_System.Domain.Entities;
using Logistics_Management_System.Domain.Enums;

namespace Logistics_Management_System.Services;

/// <summary>
/// Clase coordinadora (capa de aplicación) que orquesta toda la lógica de negocio
/// del sistema logístico. <see cref="MainForm"/> solo debe llamar métodos de esta clase;
/// nunca debe manipular estructuras de datos directamente.
/// </summary>
/// <remarks>
/// Responsabilidades:
/// • Registrar pedidos (insertar en ABB, encolar con prioridad, apilar auditoría).
/// • Despachar el siguiente pedido según prioridad (extraer de la cola min-heap).
/// • Revertir el último despacho (Undo) usando la pila de auditoría.
/// • Consultar paquetes por guía en el ABB O(log n).
/// • Calcular y reconstruir rutas óptimas con Dijkstra.
/// • Inicializar la red logística de ejemplo.
/// </remarks>
public sealed class LogisticsService
{
    // ── Estructuras de datos centrales ───────────────────────────────────────

    private readonly PackageBinarySearchTree         _packageIndex;    // ABB para búsqueda O(log n)
    private readonly MinHeapPriorityQueue<Order>     _dispatchQueue;   // Cola de prioridad de despacho
    private readonly LinkedAuditStack<AuditRecord>   _auditStack;      // Pila LIFO de auditoría
    private readonly WeightedGraph                   _logisticsGraph;  // Red logística (grafo)

    // ── Vehículo de demostración ─────────────────────────────────────────────

    private readonly Vehicle _defaultVehicle;

    // ── Contadores de IDs ────────────────────────────────────────────────────

    private int _nextOrderId   = 1;
    private int _nextCustomerId = 1;

    // ── Historial de pedidos ─────────────────────────────────────────────────

    private Order[] _allOrders;    // Arreglo dinámico de todos los pedidos registrados
    private int     _orderCount;

    // ── Algoritmos de ruteo ──────────────────────────────────────────────────

    private readonly DijkstraRouter             _dijkstra;
    private readonly RecursivePathReconstructor _reconstructor;

    // ── Constructor ──────────────────────────────────────────────────────────

    /// <summary>
    /// Inicializa el servicio: crea todas las estructuras de datos y
    /// carga la red logística de 6 nodos de ejemplo.
    /// </summary>
    public LogisticsService()
    {
        _packageIndex   = new PackageBinarySearchTree();
        _dispatchQueue  = new MinHeapPriorityQueue<Order>(32);
        _auditStack     = new LinkedAuditStack<AuditRecord>();
        _allOrders      = new Order[16];
        _orderCount     = 0;

        // Vehículo de demostración: 500 kg, hasta 50 pedidos
        _defaultVehicle = new Vehicle("VEH-001", "ABC-1234", 500.0, 50);

        // Inicializar la red de 6 nodos y 8 aristas
        _logisticsGraph = BuildSampleNetwork();
        _dijkstra       = new DijkstraRouter(_logisticsGraph);
        _reconstructor  = new RecursivePathReconstructor(_logisticsGraph);
    }

    // ── Propiedades de solo lectura para la UI ───────────────────────────────

    /// <summary>Número de pedidos actualmente en la cola de despacho.</summary>
    public int QueuedOrderCount => _dispatchQueue.Count;

    /// <summary>Número de registros en la pila de auditoría.</summary>
    public int AuditStackDepth => _auditStack.Count;

    /// <summary>Total de paquetes indexados en el ABB.</summary>
    public int IndexedPackageCount => _packageIndex.Count;

    /// <summary>Vehículo de demostración del sistema.</summary>
    public Vehicle DefaultVehicle => _defaultVehicle;

    /// <summary>Grafo de la red logística para la UI de ruteo.</summary>
    public WeightedGraph LogisticsGraph => _logisticsGraph;

    // ── Operaciones de pedidos ───────────────────────────────────────────────

    /// <summary>
    /// Registra un nuevo pedido en el sistema:
    /// 1. Crea el cliente y el pedido.
    /// 2. Agrega el paquete al pedido.
    /// 3. Indexa el paquete en el ABB.
    /// 4. Encola el pedido en la cola de prioridad (Express < Standard).
    /// 5. Registra el evento en la pila de auditoría.
    /// </summary>
    /// <param name="customerName">Nombre del cliente.</param>
    /// <param name="address">Dirección de entrega.</param>
    /// <param name="postalCode">Código postal.</param>
    /// <param name="trackingNumber">Número de guía del paquete.</param>
    /// <param name="description">Descripción del contenido.</param>
    /// <param name="weightKg">Peso en kilogramos.</param>
    /// <param name="priority">Prioridad de envío.</param>
    /// <returns>El pedido recién creado.</returns>
    /// <exception cref="InvalidOperationException">Si la guía ya existe en el ABB.</exception>
    public Order RegisterOrder(string customerName, string address, string postalCode,
                               string trackingNumber, string description,
                               double weightKg, ShipmentPriority priority)
    {
        // Validación: la guía debe ser única
        if (_packageIndex.Search(trackingNumber) is not null)
            throw new InvalidOperationException(
                $"El número de guía '{trackingNumber}' ya está registrado en el sistema.");

        // Crear entidades del dominio
        Customer customer = new(_nextCustomerId++, customerName, address, postalCode,
                                 $"{customerName.Replace(" ", "").ToLower()}@email.com");

        Package package = new(trackingNumber, description, weightKg, postalCode, priority);

        Order order = new(_nextOrderId++, customer);
        order.AddPackage(package);

        // 1. Indexar en el ABB para búsqueda rápida
        _packageIndex.Insert(package);

        // 2. Encolar según prioridad (Express=1 → mayor prioridad en min-heap)
        _dispatchQueue.Enqueue(order, (double)priority);

        // 3. Registrar en el historial de pedidos
        AppendOrder(order);

        // 4. Apilar registro de auditoría
        _auditStack.Push(new AuditRecord(order.OrderId,
            $"Pedido registrado. Paquete: {trackingNumber} | Prioridad: {priority}"));

        return order;
    }

    /// <summary>
    /// Despacha el pedido con mayor prioridad de la cola (el de menor valor de prioridad).
    /// Actualiza su estado a <see cref="OrderStatus.InTransit"/> y registra en auditoría.
    /// </summary>
    /// <returns>El pedido despachado, o <c>null</c> si la cola está vacía.</returns>
    public Order? DispatchNextOrder()
    {
        if (_dispatchQueue.IsEmpty) return null;

        Order order = _dispatchQueue.Dequeue();
        order.Status = OrderStatus.InTransit;

        // Intentar asignar al vehículo (puede fallar si está lleno)
        bool loaded = _defaultVehicle.TryLoadOrder(order);

        string nota = loaded
            ? $"Despachado → {_defaultVehicle.VehicleId}"
            : "Despachado (sin asignación de vehículo — capacidad excedida)";

        _auditStack.Push(new AuditRecord(order.OrderId, nota));
        return order;
    }

    /// <summary>
    /// Revierte el último evento registrado en la pila de auditoría (Undo).
    /// Solo devuelve el registro de auditoría; no deshace cambios de estado
    /// en entidades (en v1, el Undo es informativo de la última acción).
    /// </summary>
    /// <returns>El registro de auditoría revertido, o <c>null</c> si la pila está vacía.</returns>
    public AuditRecord? UndoLastAction()
    {
        if (_auditStack.IsEmpty) return null;
        return _auditStack.Pop();
    }

    // ── Búsqueda ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Busca un paquete por número de guía en el ABB (O(log n) promedio).
    /// </summary>
    public Package? FindPackageByTracking(string trackingNumber) =>
        _packageIndex.Search(trackingNumber);

    /// <summary>
    /// Devuelve todos los paquetes del ABB ordenados por número de guía (In-Order).
    /// </summary>
    public Package[] GetAllPackagesOrdered() =>
        _packageIndex.GetAllInOrder();

    /// <summary>
    /// Devuelve el arreglo de pedidos registrados (solo lectura).
    /// </summary>
    public (Order[] Orders, int Count) GetAllOrders() => (_allOrders, _orderCount);

    // ── Ruteo Dijkstra ───────────────────────────────────────────────────────

    /// <summary>
    /// Calcula la ruta óptima entre dos nodos de la red logística usando Dijkstra.
    /// </summary>
    /// <param name="sourceNode">Índice del nodo de origen.</param>
    /// <param name="destNode">Índice del nodo de destino.</param>
    /// <returns>Tupla con la distancia mínima y la descripción textual de la ruta.</returns>
    public (double Distance, string RouteDescription) CalculateOptimalRoute(int sourceNode, int destNode)
    {
        DijkstraRouter.DijkstraResult result = _dijkstra.ComputeShortestPaths(sourceNode);
        double  distance    = result.Distances[destNode];
        string  description = _reconstructor.BuildRouteDescription(result, destNode);
        return (distance, description);
    }

    // ── Red logística de ejemplo ─────────────────────────────────────────────

    /// <summary>
    /// Construye la red logística de ejemplo con 6 nodos y 8 aristas ponderadas.
    /// Los pesos representan distancias en kilómetros entre los nodos.
    /// </summary>
    private WeightedGraph BuildSampleNetwork()
    {
        WeightedGraph graph = new(6);

        // — Registrar los 6 nodos de la red —
        graph.AddNode(new LogisticsNode(0, "Centro Norte",  LogisticsNodeType.DistributionCenter));
        graph.AddNode(new LogisticsNode(1, "Almacén Este",  LogisticsNodeType.Warehouse));
        graph.AddNode(new LogisticsNode(2, "Centro Sur",    LogisticsNodeType.DistributionCenter));
        graph.AddNode(new LogisticsNode(3, "Punto A",       LogisticsNodeType.DeliveryPoint));
        graph.AddNode(new LogisticsNode(4, "Punto B",       LogisticsNodeType.DeliveryPoint));
        graph.AddNode(new LogisticsNode(5, "Almacén Oeste", LogisticsNodeType.Warehouse));

        // — Registrar las 8 aristas dirigidas (bidireccionales donde aplica) —
        // Nodo 0 → 1: 10 km
        graph.AddEdge(0, 1, 10);
        // Nodo 0 → 2: 20 km
        graph.AddEdge(0, 2, 20);
        // Nodo 1 → 3:  5 km
        graph.AddEdge(1, 3,  5);
        // Nodo 1 → 4: 15 km
        graph.AddEdge(1, 4, 15);
        // Nodo 2 → 4:  8 km
        graph.AddEdge(2, 4,  8);
        // Nodo 2 → 5: 12 km
        graph.AddEdge(2, 5, 12);
        // Nodo 3 → 5: 25 km
        graph.AddEdge(3, 5, 25);
        // Nodo 4 → 5:  6 km
        graph.AddEdge(4, 5,  6);

        return graph;
    }

    // ── Métodos auxiliares privados ──────────────────────────────────────────

    /// <summary>
    /// Agrega un pedido al arreglo dinámico de historial, redimensionando si es necesario.
    /// </summary>
    private void AppendOrder(Order order)
    {
        if (_orderCount == _allOrders.Length)
        {
            Order[] expanded = new Order[_allOrders.Length * 2];
            for (int i = 0; i < _orderCount; i++)
                expanded[i] = _allOrders[i];
            _allOrders = expanded;
        }
        _allOrders[_orderCount++] = order;
    }
}
