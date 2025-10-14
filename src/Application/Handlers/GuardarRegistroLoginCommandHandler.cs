using FluentValidation;
using ICCorp.Login.Application.Commands;
using ICCorp.Login.Application.Interfaces;
using ICCorp.Login.BuildingBlocks.Abstractions;
using ICCorp.Login.BuildingBlocks.Results;
using ICCorp.Login.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ICCorp.Login.Application.Handlers;

/// <summary>
/// Command handler for saving login registration records
/// </summary>
public class GuardarRegistroLoginCommandHandler
{
    private readonly IRegistroLoginRepository _repository;
    private readonly IValidator<GuardarRegistroLoginCommand> _validator;
    private readonly ICorrelationContext _correlationContext;
    private readonly ILogger<GuardarRegistroLoginCommandHandler> _logger;

    public GuardarRegistroLoginCommandHandler(
        IRegistroLoginRepository repository,
        IValidator<GuardarRegistroLoginCommand> validator,
        ICorrelationContext correlationContext,
        ILogger<GuardarRegistroLoginCommandHandler> logger)
    {
        _repository = repository;
        _validator = validator;
        _correlationContext = correlationContext;
        _logger = logger;
    }

    public async Task<Result> HandleAsync(
        GuardarRegistroLoginCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate command
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                _logger.LogWarning(
                    "Validation failed for GuardarRegistroLoginCommand. CorrelationId: {CorrelationId}, Errors: {Errors}",
                    _correlationContext.CorrelationId,
                    errors);
                return Result.Failure($"Validation failed: {errors}");
            }

            // Create domain entity (with domain validation)
            var registro = RegistroLogin.Create(
                command.Email,
                command.IdAplicacion,
                command.Exito,
                command.Glosa,
                command.Ip,
                command.Fecha);

            // Persist
            await _repository.AddAsync(registro, cancellationToken);

            _logger.LogInformation(
                "Login registration saved successfully. CorrelationId: {CorrelationId}, Email: {Email}, App: {IdAplicacion}, Success: {Exito}",
                _correlationContext.CorrelationId,
                command.Email,
                command.IdAplicacion,
                command.Exito);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error saving login registration. CorrelationId: {CorrelationId}, Email: {Email}",
                _correlationContext.CorrelationId,
                command.Email);
            return Result.Failure($"Failed to save login registration: {ex.Message}");
        }
    }
}



