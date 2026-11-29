namespace Logistics_Management_System.Domain.Entities;

/// <summary>
/// Registro inmutable de auditoría que captura un evento del sistema
/// (registro, despacho, cancelación, etc.) para almacenarse en la pila de auditoría.
/// </summary>
public sealed class AuditRecord
{
    /// <summary>Momento exacto en que ocurrió el evento.</summary>
    public DateTime Timestamp { get; }

    /// <summary>Descripción legible del evento auditado.</summary>
    public string Description { get; }

    /// <summary>Identificador del pedido involucrado en el evento.</summary>
    public int OrderId { get; }

    /// <summary>
    /// Crea un registro de auditoría para el pedido y la descripción indicados.
    /// </summary>
    public AuditRecord(int orderId, string description)
    {
        OrderId     = orderId;
        Description = description;
        Timestamp   = DateTime.Now;
    }

    /// <inheritdoc/>
    public override string ToString() =>
        $"[{Timestamp:HH:mm:ss}] Pedido #{OrderId}: {Description}";
}
