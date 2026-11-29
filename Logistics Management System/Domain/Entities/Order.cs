using Logistics_Management_System.Domain.Enums;

namespace Logistics_Management_System.Domain.Entities;

/// <summary>
/// Representa un pedido de envío que agrupa uno o más paquetes
/// y los asocia a un cliente específico.
/// </summary>
public sealed class Order
{
    // ── Propiedades ──────────────────────────────────────────────────────────

    /// <summary>Identificador único del pedido.</summary>
    public int OrderId { get; }

    /// <summary>Cliente propietario del pedido.</summary>
    public Customer Customer { get; }

    /// <summary>Arreglo de paquetes que componen el pedido.</summary>
    public Package[] Packages { get; private set; }

    /// <summary>Número actual de paquetes en el arreglo.</summary>
    public int PackageCount { get; private set; }

    /// <summary>Estado actual del pedido dentro de su ciclo de vida.</summary>
    public OrderStatus Status { get; set; }

    /// <summary>Prioridad de despacho heredada del paquete más urgente.</summary>
    public ShipmentPriority Priority { get; private set; }

    /// <summary>Fecha y hora de creación del pedido.</summary>
    public DateTime CreatedAt { get; }

    // ── Campos internos ──────────────────────────────────────────────────────

    private const int InitialCapacity = 4; // Capacidad inicial del arreglo de paquetes

    // ── Constructor ──────────────────────────────────────────────────────────

    /// <summary>
    /// Inicializa un pedido vacío asociado al cliente indicado.
    /// </summary>
    public Order(int orderId, Customer customer)
    {
        OrderId      = orderId;
        Customer     = customer;
        Packages     = new Package[InitialCapacity];
        PackageCount = 0;
        Status       = OrderStatus.Pending;
        Priority     = ShipmentPriority.Standard;
        CreatedAt    = DateTime.Now;
    }

    // ── Métodos públicos ─────────────────────────────────────────────────────

    /// <summary>
    /// Agrega un paquete al pedido y actualiza la prioridad si el nuevo
    /// paquete es más urgente que los existentes.
    /// </summary>
    /// <param name="package">Paquete a incorporar.</param>
    public void AddPackage(Package package)
    {
        // Redimensionamiento manual cuando el arreglo está lleno
        if (PackageCount == Packages.Length)
        {
            Package[] expanded = new Package[Packages.Length * 2];
            for (int i = 0; i < PackageCount; i++)
                expanded[i] = Packages[i];
            Packages = expanded;
        }

        Packages[PackageCount++] = package;

        // Actualizar prioridad del pedido al valor más urgente (menor enum)
        if ((int)package.Priority < (int)Priority)
            Priority = package.Priority;
    }

    /// <summary>
    /// Calcula el peso total de todos los paquetes del pedido.
    /// </summary>
    public double TotalWeightKg()
    {
        double total = 0;
        for (int i = 0; i < PackageCount; i++)
            total += Packages[i].WeightKg;
        return total;
    }

    /// <inheritdoc/>
    public override string ToString() =>
        $"Pedido #{OrderId} | Cliente: {Customer.FullName} | " +
        $"Paquetes: {PackageCount} | Estado: {Status} | Prioridad: {Priority}";
}
