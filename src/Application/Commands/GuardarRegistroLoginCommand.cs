namespace ICCorp.Login.Application.Commands;

/// <summary>
/// Command to save a login registration record
/// </summary>
public record GuardarRegistroLoginCommand(
    string Email,
    string IdAplicacion,
    bool Exito,
    string Glosa,
    string Ip,
    DateTime Fecha
);



