namespace Logistics_Management_System.Domain.Entities;

/// <summary>
/// Representa un vehículo de reparto con capacidad limitada en peso y número de paquetes.
/// Gestiona su propia carga mediante arreglos dinámicos propios (sin colecciones nativas).
/// </summary>
public sealed class Vehicle
{
    // ── Propiedades ──────────────────────────────────────────────────────────

    /// <summary>Identificador único del vehículo (ej. "VEH-001").</summary>
    public string VehicleId { get; }

    /// <summary>Placa del vehículo.</summary>
    public string LicensePlate { get; set; }

    /// <summary>Capacidad máxima de carga en kilogramos.</summary>
    public double MaxWeightKg { get; }

    /// <summary>Número máximo de paquetes que puede transportar.</summary>
    public int MaxPackageCount { get; }

    /// <summary>Pedidos actualmente asignados al vehículo.</summary>
    public Order[] AssignedOrders { get; private set; }

    /// <summary>Número de pedidos asignados actualmente.</summary>
    public int AssignedOrderCount { get; private set; }

    // ── Constructor ──────────────────────────────────────────────────────────

    /// <summary>
    /// Crea un vehículo con sus límites de capacidad.
    /// </summary>
    /// <param name="vehicleId">Identificador único.</param>
    /// <param name="licensePlate">Placa registrada.</param>
    /// <param name="maxWeightKg">Peso máximo de carga en kg.</param>
    /// <param name="maxPackageCount">Número máximo de paquetes.</param>
    public Vehicle(string vehicleId, string licensePlate, double maxWeightKg, int maxPackageCount)
    {
        VehicleId       = vehicleId;
        LicensePlate    = licensePlate;
        MaxWeightKg     = maxWeightKg;
        MaxPackageCount = maxPackageCount;
        AssignedOrders  = new Order[maxPackageCount];
        AssignedOrderCount = 0;
    }

    // ── Métodos públicos ─────────────────────────────────────────────────────

    /// <summary>
    /// Calcula el peso total actualmente cargado en el vehículo.
    /// </summary>
    public double CurrentWeightKg()
    {
        double total = 0;
        for (int i = 0; i < AssignedOrderCount; i++)
            total += AssignedOrders[i].TotalWeightKg();
        return total;
    }

    /// <summary>
    /// Intenta asignar un pedido al vehículo, validando capacidad de peso y número de paquetes.
    /// </summary>
    /// <param name="order">Pedido a asignar.</param>
    /// <returns><c>true</c> si la asignación fue exitosa; <c>false</c> si excede la capacidad.</returns>
    public bool TryLoadOrder(Order order)
    {
        // Validación: no exceder el número máximo de pedidos
        if (AssignedOrderCount >= MaxPackageCount)
            return false;

        // Validación: no exceder el peso máximo de carga
        if (CurrentWeightKg() + order.TotalWeightKg() > MaxWeightKg)
            return false;

        // Redimensionar si el arreglo interno está lleno
        if (AssignedOrderCount == AssignedOrders.Length)
        {
            Order[] expanded = new Order[AssignedOrders.Length * 2];
            for (int i = 0; i < AssignedOrderCount; i++)
                expanded[i] = AssignedOrders[i];
            AssignedOrders = expanded;
        }

        AssignedOrders[AssignedOrderCount++] = order;
        return true;
    }

    /// <inheritdoc/>
    public override string ToString() =>
        $"{VehicleId} ({LicensePlate}) — Carga: {CurrentWeightKg():F2}/{MaxWeightKg} kg " +
        $"| Pedidos: {AssignedOrderCount}/{MaxPackageCount}";
}
