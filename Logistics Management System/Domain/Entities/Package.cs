using Logistics_Management_System.Domain.Enums;

namespace Logistics_Management_System.Domain.Entities;

/// <summary>
/// Representa un paquete físico que forma parte de un pedido.
/// Es la unidad mínima de envío dentro del sistema logístico.
/// </summary>
public sealed class Package
{
    // ── Propiedades ──────────────────────────────────────────────────────────

    /// <summary>Número de guía único para rastreo (ej. "TRK-00042").</summary>
    public string TrackingNumber { get; }

    /// <summary>Descripción corta del contenido del paquete.</summary>
    public string Description { get; set; }

    /// <summary>Peso del paquete en kilogramos.</summary>
    public double WeightKg { get; set; }

    /// <summary>Código postal de destino.</summary>
    public string DestinationPostalCode { get; set; }

    /// <summary>Prioridad de envío: Express o Estándar.</summary>
    public ShipmentPriority Priority { get; set; }

    // ── Constructor ──────────────────────────────────────────────────────────

    /// <summary>
    /// Crea un paquete con todos sus atributos de envío.
    /// </summary>
    /// <exception cref="ArgumentException">Si el peso es menor o igual a cero.</exception>
    public Package(string trackingNumber, string description, double weightKg,
                   string destinationPostalCode, ShipmentPriority priority)
    {
        // Validación: el peso debe ser un valor positivo
        if (weightKg <= 0)
            throw new ArgumentException("El peso del paquete debe ser mayor a cero.", nameof(weightKg));

        TrackingNumber        = trackingNumber;
        Description           = description;
        WeightKg              = weightKg;
        DestinationPostalCode = destinationPostalCode;
        Priority              = priority;
    }

    /// <inheritdoc/>
    public override string ToString() =>
        $"{TrackingNumber} | {Description} | {WeightKg:F2} kg | {Priority}";
}
