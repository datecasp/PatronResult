using Ardalis.Result;
using FluentValidation;
using Microsoft.Extensions.Logging;
using PatronResult.Models;
using PatronResult.Services.Interfaces;
using PatronResult.Shared.Extensions;

namespace PatronResult.Services;

public class ProcessService : IProcessService
{
    private readonly IProcessInfra _processInfra;
    private readonly IValidator<DtoEjemplo> _validator;
    private readonly ILogger<ProcessService> _logger;

    public ProcessService(ILogger<ProcessService> logger, IProcessInfra processInfra, IValidator<DtoEjemplo> validator)
    {
        _logger = logger;
        _processInfra = processInfra;
        _validator = validator;
    }

    public async Task<int> ProcessAsync()
    {
        var result = (await _processInfra.GetEntidadEjemplo("identidad1"))
            .Tap(dto =>
            {
                _logger.LogInformation("Nombre Completo: {NombreCompleto}", dto.NombreCompleto);
                _logger.LogInformation("Descripción: {Descripcion}", dto.Descripcion);
            });

        if (result.IsSuccess) return 0;
        return 1;
    }
}
