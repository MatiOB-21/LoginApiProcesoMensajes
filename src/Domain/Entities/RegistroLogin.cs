using ICCorp.Login.Domain.Exceptions;
using MongoDB.Bson.Serialization.Attributes;

namespace ICCorp.Login.Domain.Entities;

/// <summary>
/// Domain entity representing a login attempt registration
/// </summary>
[BsonCollection("RegistroLogins")]
public class RegistroLogin : BaseEntity
{
    [BsonElement("email")]
    public string Email { get; private set; } = string.Empty;

    [BsonElement("idAplicacion")]
    public string IdAplicacion { get; private set; } = string.Empty;

    [BsonElement("exito")]
    public bool Exito { get; private set; }

    [BsonElement("glosa")]
    public string Glosa { get; private set; } = string.Empty;

    [BsonElement("ip")]
    public string Ip { get; private set; } = string.Empty;

    [BsonElement("fecha")]
    public DateTime Fecha { get; private set; }

    // Private parameterless constructor for MongoDB deserialization
    private RegistroLogin() { }

    /// <summary>
    /// Creates a new login registration record
    /// </summary>
    public static RegistroLogin Create(
        string email,
        string idAplicacion,
        bool exito,
        string glosa,
        string ip,
        DateTime fecha)
    {
        var registro = new RegistroLogin
        {
            Email = email?.Trim() ?? string.Empty,
            IdAplicacion = idAplicacion?.Trim() ?? string.Empty,
            Exito = exito,
            Glosa = glosa?.Trim() ?? string.Empty,
            Ip = ip?.Trim() ?? string.Empty,
            Fecha = fecha,
            CreatedAt = DateTime.UtcNow
        };

        registro.Validate();
        return registro;
    }

    /// <summary>
    /// Domain validation rules
    /// </summary>
    private void Validate()
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(Email))
            errors.Add("Email is required");
        else if (!IsValidEmail(Email))
            errors.Add("Email format is invalid");

        if (string.IsNullOrWhiteSpace(IdAplicacion))
            errors.Add("Application ID is required");

        if (string.IsNullOrWhiteSpace(Ip))
            errors.Add("IP address is required");

        if (Fecha == default || Fecha > DateTime.UtcNow.AddMinutes(5))
            errors.Add("Date is invalid or in the future");

        if (errors.Any())
            throw new DomainValidationException($"RegistroLogin validation failed: {string.Join(", ", errors)}");
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}



