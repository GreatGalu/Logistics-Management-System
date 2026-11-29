namespace Logistics_Management_System.Domain.Entities;

/// <summary>
/// Representa a un cliente registrado en el sistema logístico.
/// </summary>
public sealed class Customer
{
    // ── Propiedades ──────────────────────────────────────────────────────────

    /// <summary>Identificador único del cliente.</summary>
    public int Id { get; }

    /// <summary>Nombre completo del cliente.</summary>
    public string FullName { get; set; }

    /// <summary>Dirección de entrega principal del cliente.</summary>
    public string Address { get; set; }

    /// <summary>Código postal del domicilio de entrega.</summary>
    public string PostalCode { get; set; }

    /// <summary>Correo electrónico de contacto.</summary>
    public string Email { get; set; }

    // ── Constructor ──────────────────────────────────────────────────────────

    /// <summary>
    /// Inicializa un cliente con todos sus datos obligatorios.
    /// </summary>
    /// <param name="id">Identificador único.</param>
    /// <param name="fullName">Nombre completo.</param>
    /// <param name="address">Dirección de entrega.</param>
    /// <param name="postalCode">Código postal.</param>
    /// <param name="email">Correo electrónico.</param>
    public Customer(int id, string fullName, string address, string postalCode, string email)
    {
        Id         = id;
        FullName   = fullName;
        Address    = address;
        PostalCode = postalCode;
        Email      = email;
    }

    /// <inheritdoc/>
    public override string ToString() => $"[{Id}] {FullName} — {PostalCode}";
}
